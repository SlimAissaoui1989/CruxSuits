using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxIT.Library.DataToolkit.EntityFramework.Enums;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Interceptors;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Linq.Expressions;
using System.Data;
using AutoMapper;
using CruxSuits.Services.Files.Domain;
using CruxSuits.Services.Files.Infrastructure.Storage;

namespace CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories
{
    public class UploadedFileRepository : FilesRepository<UploadedFile, Guid>, IUploadedFileRepository
    {
        private readonly string _fileStorageRoot;
        private readonly PendingFileStorageOperations _pendingFileStorageOperations;
        private readonly IFilesUnitOfWork _unitOfWork;
        private readonly IFileStorageWriter _fileStorageWriter;
        private readonly ILogger<UploadedFileRepository> _logger;

        public UploadedFileRepository(
            IFilesUnitOfWork unitOfWork,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            PendingFileStorageOperations pendingFileStorageOperations,
            IFileStorageWriter fileStorageWriter,
            ILogger<UploadedFileRepository> logger,
            IMapper mapper)
            : base(unitOfWork, mapper)
        {
            _pendingFileStorageOperations = pendingFileStorageOperations;
            _fileStorageWriter = fileStorageWriter;
            _logger = logger;
            var configuredRoot = configuration["FileStorage:RootPath"];
            _fileStorageRoot = string.IsNullOrWhiteSpace(configuredRoot)
                ? Path.Combine(environment.ContentRootPath, "UploadedFiles")
                : Path.IsPathRooted(configuredRoot)
                    ? configuredRoot
                    : Path.Combine(environment.ContentRootPath, configuredRoot);

            _unitOfWork = unitOfWork;
        }

        public override async Task<UploadedFile> AddAsync(UploadedFile entity, CancellationToken cancellationToken = default)
        {
            var content = entity.Content
                ?? throw new InvalidOperationException("File content is required.");
            UploadedFileRules.RequireContent(content);

            entity.Id = Guid.NewGuid();
            entity.Extension = Path.GetExtension(entity.OriginalFileName);
            entity.FileType = string.IsNullOrEmpty(entity.Extension)
                ? "application/octet-stream"
                : CxMimeTypeHelper.GetContentType(entity.Extension);
            entity.SystemFileName = CreateSystemFileName(entity);
            entity.SizeInBytes = content.LongLength;

            if (entity.IsSavedInDatabase)
            {
                return await base.AddAsync(entity, cancellationToken);
            }

            var contextId = _unitOfWork.DbContext.ContextId.InstanceId;
            string? temporaryPath = null;

            try
            {
                var stagedFile = await StageFileAsync(entity, content, cancellationToken);
                temporaryPath = stagedFile.TemporaryPath;
                entity.Content = null;
                entity.AbsolutePath = stagedFile.DestinationPath;

                return await base.AddAsync(entity, cancellationToken);
            }
            catch
            {
                if (temporaryPath is not null)
                    _pendingFileStorageOperations.Remove(contextId, temporaryPath);
                entity.AbsolutePath = null;
                entity.Content = content;
                throw;
            }
        }

        public override async Task<UploadedFile> UpdateAsync(UploadedFile entity, CancellationToken cancellationToken = default)
        {
            var context = _unitOfWork.DbContext;

            var existingFile = await DbSet.FindAsync(entity.Id, cancellationToken) ?? throw NotFoundByIdException(entity.Id);

            var storageChanged = existingFile.IsSavedInDatabase != entity.IsSavedInDatabase;
            var requestedStorageLocation = entity.IsSavedInDatabase;

            if (storageChanged && existingFile.IsSavedInDatabase && !requestedStorageLocation)
                return await MoveDatabaseStoredFileToDiskAsync(existingFile, entity, cancellationToken);

            if (!storageChanged && existingFile.IsSavedInDatabase && requestedStorageLocation)
                return await UpdateDatabaseStoredFileAsync(existingFile, entity, cancellationToken);

            var contextId = context.ContextId.InstanceId;
            string? previousDiskPath = null;

            try
            {
                if (storageChanged)
                {
                    await NormalizeStorageContentAsync(existingFile, cancellationToken);
                    if (requestedStorageLocation)
                    {
                        previousDiskPath = GetRequiredAbsolutePath(existingFile);
                        _pendingFileStorageOperations.RegisterDeleteOnCommit(contextId, previousDiskPath);

                        existingFile.IsSavedInDatabase = true;
                        existingFile.AbsolutePath = null;
                    }
                }
                existingFile.Description = entity.Description;
                existingFile.IsPublic = entity.IsPublic;

                return await base.UpdateAsync(existingFile, cancellationToken);
            }
            catch
            {
                if (previousDiskPath is not null)
                {
                    _pendingFileStorageOperations.CancelDeleteOnCommit(
                        contextId,
                        previousDiskPath);
                }

                throw;
            }
        }

        public override async Task RemoveAsync(UploadedFile entity, CancellationToken cancellationToken = default)
        {
            var context = _unitOfWork.DbContext;

            if (context.Database.IsRelational())
            {
                await RemoveWithConcurrencyProtectionAsync(entity.Id, cancellationToken);
                return;
            }

            var existingFile = await DbSet.FindAsync(entity.Id, cancellationToken) ?? throw NotFoundByIdException(entity.Id);
            var contextId = context.ContextId.InstanceId;
            string? diskPath = null;

            try
            {
                if (!existingFile.IsSavedInDatabase)
                {
                    diskPath = GetRequiredAbsolutePath(existingFile);
                    _pendingFileStorageOperations.RegisterDeleteOnCommit(contextId, diskPath);
                }

                await base.RemoveAsync(entity, cancellationToken);
            }
            catch
            {
                if (diskPath is not null)
                    _pendingFileStorageOperations.CancelDeleteOnCommit(contextId, diskPath);

                throw;
            }
        }

        public async Task RecoverPendingDiskMovesAsync(CancellationToken cancellationToken = default)
        {
            var pendingIds = await GetFilesContext().PendingUploadedFileStorageMoves
                .AsNoTracking()
                .Select(move => move.UploadedFileId)
                .ToListAsync(cancellationToken);

            foreach (var id in pendingIds)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await CompletePendingDiskMoveAsync(id, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Could not recover disk storage move for uploaded file {UploadedFileId}.", id);
                }
            }
        }

        private async Task<UploadedFile> MoveDatabaseStoredFileToDiskAsync(
            UploadedFile existingFile,
            UploadedFile update,
            CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            IDbContextTransaction? transaction = null;
            try
            {
                if (context.Database.IsRelational())
                {
                    transaction = await context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable,
                        cancellationToken);
                }

                var currentSnapshot = await LoadFileForUpdateAsync(existingFile.Id, cancellationToken);
                if (currentSnapshot is null)
                    throw NotFoundByIdException(existingFile.Id);

                var current = GetTrackedFile(currentSnapshot, existingFile);
                if (!currentSnapshot.IsSavedInDatabase)
                {
                    current.Description = update.Description;
                    current.IsPublic = update.IsPublic;
                    await base.UpdateAsync(current, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                    if (transaction is not null)
                        await transaction.CommitAsync(cancellationToken);
                    return current;
                }

                var pendingSnapshot = await LoadPendingMoveForUpdateAsync(existingFile.Id, cancellationToken);
                var pendingMove = pendingSnapshot is null
                    ? null
                    : GetTrackedPendingMove(pendingSnapshot);

                if (pendingMove is null)
                {
                    var originalContent = currentSnapshot.Content
                        ?? throw new InvalidOperationException(
                            $"Uploaded file '{currentSnapshot.Id}' is marked as stored in the database, but its content is missing.");
                    var directoryPath = Path.Combine(_fileStorageRoot, CreateUserFolderName());
                    var destinationPath = Path.GetFullPath(Path.Combine(directoryPath, currentSnapshot.SystemFileName));
                    pendingMove = new PendingUploadedFileStorageMove
                    {
                        UploadedFileId = currentSnapshot.Id,
                        Content = originalContent.ToArray(),
                        DestinationPath = destinationPath,
                        CreatedAtUtc = DateTime.UtcNow
                    };
                    context.PendingUploadedFileStorageMoves.Add(pendingMove);
                }

                current.Description = update.Description;
                current.IsPublic = update.IsPublic;
                await base.UpdateAsync(current, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                if (transaction is not null)
                    await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                if (transaction is not null)
                {
                    try
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch
                    {
                        // Keep the original database or disk failure.
                    }
                }

                throw;
            }
            finally
            {
                if (transaction is not null)
                    await transaction.DisposeAsync();
            }

            var completedFile = await CompletePendingDiskMoveAsync(existingFile.Id, cancellationToken);
            if (completedFile is not null)
                return completedFile;

            if (!await DbSet.AnyAsync(file => file.Id == existingFile.Id, cancellationToken))
                throw NotFoundByIdException(existingFile.Id);

            throw new CxException(
                CxHttpStatusCode.BadRequest,
                $"The storage move for uploaded file '{existingFile.Id}' was cancelled by a concurrent update.");
        }

        private async Task<UploadedFile> UpdateDatabaseStoredFileAsync(
            UploadedFile existingFile,
            UploadedFile update,
            CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            IDbContextTransaction? transaction = null;
            try
            {
                if (context.Database.IsRelational())
                {
                    transaction = await context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable,
                        cancellationToken);
                }

                var currentSnapshot = await LoadFileForUpdateAsync(existingFile.Id, cancellationToken)
                    ?? throw NotFoundByIdException(existingFile.Id);
                if (!currentSnapshot.IsSavedInDatabase)
                {
                    throw new CxException(
                        CxHttpStatusCode.BadRequest,
                        $"Uploaded file '{existingFile.Id}' changed storage location concurrently. Retry the update with its current storage location.");
                }

                if (await LoadPendingMoveForUpdateAsync(existingFile.Id, cancellationToken) is not null)
                {
                    throw new CxException(
                        CxHttpStatusCode.BadRequest,
                        $"Uploaded file '{existingFile.Id}' has a pending move to disk. Retry after the move completes.");
                }

                var current = GetTrackedFile(currentSnapshot, existingFile);
                current.Description = update.Description;
                current.IsPublic = update.IsPublic;
                await base.UpdateAsync(current, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                if (transaction is not null)
                    await transaction.CommitAsync(cancellationToken);
                return current;
            }
            catch
            {
                if (transaction is not null)
                {
                    try
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch
                    {
                        // Keep the original database failure.
                    }
                }

                throw;
            }
            finally
            {
                if (transaction is not null)
                    await transaction.DisposeAsync();
            }
        }

        private async Task<UploadedFile?> CompletePendingDiskMoveAsync(
            Guid uploadedFileId,
            CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            IDbContextTransaction? transaction = null;
            string? cleanupPath = null;

            try
            {
                if (context.Database.IsRelational())
                {
                    transaction = await context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable,
                        cancellationToken);
                }

                // Lock the file before the pending row so move, retry, and delete use one lock order.
                var fileSnapshot = await LoadFileForUpdateAsync(uploadedFileId, cancellationToken);
                var pendingSnapshot = await LoadPendingMoveForUpdateAsync(uploadedFileId, cancellationToken);

                if (pendingSnapshot is null)
                {
                    if (transaction is not null)
                        await transaction.CommitAsync(cancellationToken);

                    if (fileSnapshot is null || fileSnapshot.IsSavedInDatabase)
                        return null;

                    return GetTrackedFile(fileSnapshot);
                }

                var pendingMove = GetTrackedPendingMove(pendingSnapshot);
                if (fileSnapshot is null)
                {
                    cleanupPath = pendingSnapshot.DestinationPath;
                    context.PendingUploadedFileStorageMoves.Remove(pendingMove);
                    await context.SaveChangesAsync(cancellationToken);
                    if (transaction is not null)
                        await transaction.CommitAsync(cancellationToken);
                    return null;
                }

                var file = GetTrackedFile(fileSnapshot);
                if (!fileSnapshot.IsSavedInDatabase)
                {
                    cleanupPath = string.Equals(
                        fileSnapshot.AbsolutePath,
                        pendingSnapshot.DestinationPath,
                        StringComparison.OrdinalIgnoreCase)
                        ? null
                        : pendingSnapshot.DestinationPath;
                    context.PendingUploadedFileStorageMoves.Remove(pendingMove);
                    await context.SaveChangesAsync(cancellationToken);
                    if (transaction is not null)
                        await transaction.CommitAsync(cancellationToken);
                    return file;
                }

                if (fileSnapshot.Content is null
                    || !fileSnapshot.Content.AsSpan().SequenceEqual(pendingSnapshot.Content))
                {
                    cleanupPath = pendingSnapshot.DestinationPath;
                    context.PendingUploadedFileStorageMoves.Remove(pendingMove);
                    await context.SaveChangesAsync(cancellationToken);
                    if (transaction is not null)
                        await transaction.CommitAsync(cancellationToken);
                    return null;
                }

                await _fileStorageWriter.WriteAndVerifyAsync(
                    pendingSnapshot.DestinationPath,
                    pendingSnapshot.Content,
                    cancellationToken);

                file.IsSavedInDatabase = false;
                file.Content = null;
                file.AbsolutePath = pendingSnapshot.DestinationPath;
                context.PendingUploadedFileStorageMoves.Remove(pendingMove);
                await context.SaveChangesAsync(cancellationToken);
                if (transaction is not null)
                    await transaction.CommitAsync(cancellationToken);

                return file;
            }
            catch
            {
                if (transaction is not null)
                {
                    try
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch
                    {
                        // Keep the original database or disk failure.
                    }
                }

                context.ChangeTracker.Clear();
                throw;
            }
            finally
            {
                if (transaction is not null)
                    await transaction.DisposeAsync();

                if (cleanupPath is not null)
                {
                    _fileStorageWriter.DeleteIfExists(cleanupPath);
                    _fileStorageWriter.DeleteIfExists($"{cleanupPath}.pending");
                }
            }
        }

        private async Task RemoveWithConcurrencyProtectionAsync(Guid uploadedFileId, CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            await using var transaction = await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var fileSnapshot = await LoadFileForUpdateAsync(uploadedFileId, cancellationToken)
                ?? throw NotFoundByIdException(uploadedFileId);
            var file = GetTrackedFile(fileSnapshot);
            var pendingSnapshot = await LoadPendingMoveForUpdateAsync(uploadedFileId, cancellationToken);

            if (pendingSnapshot is not null)
            {
                _pendingFileStorageOperations.RegisterDeleteOnCommit(
                    context.ContextId.InstanceId,
                    pendingSnapshot.DestinationPath);
                _pendingFileStorageOperations.RegisterDeleteOnCommit(
                    context.ContextId.InstanceId,
                    $"{pendingSnapshot.DestinationPath}.pending");
                context.PendingUploadedFileStorageMoves.Remove(GetTrackedPendingMove(pendingSnapshot));
            }
            else if (!fileSnapshot.IsSavedInDatabase)
            {
                _pendingFileStorageOperations.RegisterDeleteOnCommit(
                    context.ContextId.InstanceId,
                    GetRequiredAbsolutePath(fileSnapshot));
            }

            await base.RemoveAsync(file, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        private async Task<UploadedFile?> LoadFileForUpdateAsync(Guid uploadedFileId, CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            var query = context.Database.IsRelational()
                ? context.UploadedFiles.FromSqlInterpolated(
                    $"SELECT * FROM [UploadedFiles] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {uploadedFileId}")
                : context.UploadedFiles;
            return await query.AsNoTracking().SingleOrDefaultAsync(file => file.Id == uploadedFileId, cancellationToken);
        }

        private async Task<PendingUploadedFileStorageMove?> LoadPendingMoveForUpdateAsync(
            Guid uploadedFileId,
            CancellationToken cancellationToken)
        {
            var context = GetFilesContext();
            var query = context.Database.IsRelational()
                ? context.PendingUploadedFileStorageMoves.FromSqlInterpolated(
                    $"SELECT * FROM [PendingUploadedFileStorageMoves] WITH (UPDLOCK, HOLDLOCK) WHERE [UploadedFileId] = {uploadedFileId}")
                : context.PendingUploadedFileStorageMoves;
            return await query.AsNoTracking()
                .SingleOrDefaultAsync(move => move.UploadedFileId == uploadedFileId, cancellationToken);
        }

        private UploadedFile GetTrackedFile(UploadedFile snapshot, UploadedFile? tracked = null)
        {
            var context = GetFilesContext();
            tracked ??= context.UploadedFiles.Local.SingleOrDefault(file => file.Id == snapshot.Id);
            if (tracked is null)
            {
                context.Attach(snapshot);
                return snapshot;
            }

            context.Entry(tracked).CurrentValues.SetValues(snapshot);
            return tracked;
        }

        private PendingUploadedFileStorageMove GetTrackedPendingMove(PendingUploadedFileStorageMove snapshot)
        {
            var context = GetFilesContext();
            var tracked = context.PendingUploadedFileStorageMoves.Local
                .SingleOrDefault(move => move.UploadedFileId == snapshot.UploadedFileId);
            if (tracked is null)
            {
                context.Attach(snapshot);
                return snapshot;
            }

            context.Entry(tracked).CurrentValues.SetValues(snapshot);
            return tracked;
        }

        private FilesContext GetFilesContext() =>
            _unitOfWork.DbContext as FilesContext
            ?? throw new InvalidOperationException("The file unit of work must use FilesContext.");

        public Task<UploadedFile?> GetPublicForDownloadAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return GetFileForDownloadAsync(id, true, cancellationToken);
        }

        public Task<UploadedFile?> GetPrivateForDownloadAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return GetFileForDownloadAsync(id, false, cancellationToken);
        }

        private async Task<UploadedFile?> GetFileForDownloadAsync(Guid id, bool isPublic, CancellationToken cancellationToken = default)
        {
            var uploadedFile = await this.AsNoTracking()
                .GetFirstOrDefaultAsync(file => file.Id == id && file.IsPublic == isPublic, cancellationToken);

            if (uploadedFile is null) return null;
            await NormalizeStorageContentAsync(uploadedFile, cancellationToken);
            return uploadedFile;
        }

        private async Task NormalizeStorageContentAsync(UploadedFile entity, CancellationToken cancellationToken = default)
        {
            if (entity.IsSavedInDatabase)
            {
                if (entity.Content is null)
                    throw new InvalidOperationException($"Uploaded file '{entity.Id}' is marked as stored in the database, but its content is missing.");

                return;
            }

            var filePath = GetRequiredAbsolutePath(entity);

            if (!File.Exists(filePath))
                throw new InvalidOperationException($"Uploaded file '{entity.Id}' is missing from disk at the recorded path '{filePath}'.");

            entity.Content = await File.ReadAllBytesAsync(filePath, cancellationToken);
        }

        private async Task<StagedFile> StageFileAsync(
            UploadedFile entity,
            byte[] content,
            CancellationToken cancellationToken)
        {
            var directoryPath = Path.Combine(_fileStorageRoot, CreateUserFolderName());
            var destinationPath = Path.GetFullPath(Path.Combine(directoryPath, entity.SystemFileName));
            var temporaryPath = $"{destinationPath}.pending";
            var contextId = _unitOfWork.DbContext.ContextId.InstanceId;

            try
            {
                Directory.CreateDirectory(directoryPath);
                await File.WriteAllBytesAsync(temporaryPath, content, cancellationToken);
                _pendingFileStorageOperations.Register(contextId, temporaryPath, destinationPath);
                return new StagedFile(temporaryPath, destinationPath);
            }
            catch
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
                throw;
            }
        }

        private static string GetRequiredAbsolutePath(UploadedFile entity)
        {
            if (string.IsNullOrWhiteSpace(entity.AbsolutePath))
            {
                throw new InvalidOperationException(
                    $"Uploaded file '{entity.Id}' is stored on disk, but its path is missing.");
            }

            return Path.GetFullPath(entity.AbsolutePath);
        }

        private sealed record StagedFile(string TemporaryPath, string DestinationPath);

        private string CreateSystemFileName(UploadedFile entity)
        {
            var originalName = entity.OriginalFileName.Replace('\\', '/');
            originalName = Path.GetFileNameWithoutExtension(originalName);
            originalName = SanitizeFileNamePart(originalName);

            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff", CultureInfo.InvariantCulture);

            var extensionValue = entity.Extension;
            var extension = Truncate(SanitizeFileNamePart(extensionValue.Trim().TrimStart('.')), 10);
            var extensionSuffix = string.IsNullOrEmpty(extension) ? string.Empty : $".{extension}";
            var suffix = $"_{timestamp}{extensionSuffix}";
            var maxOriginalNameLength = Math.Max(1, 255 - suffix.Length);

            return $"{Truncate(string.IsNullOrWhiteSpace(originalName) ? "file" : originalName, maxOriginalNameLength)}{suffix}";
        }

        private string CreateUserFolderName()
        {
            string currentUserName = _unitOfWork.CurrentUserName!;
            var userName = SanitizeFileNamePart(currentUserName);

            var userId = _unitOfWork.CurrentUserId!;
            return $"{userName}_{userId}";
        }

        private static string SanitizeFileNamePart(string value)
        {
            const string invalidCharacters = "<>:\"/\\|?*";

            return new string(value
                .Select(character => char.IsControl(character) || invalidCharacters.Contains(character) ? '_' : character)
                .ToArray())
                .Trim()
                .Trim('.');
        }

        private static string Truncate(string value, int maxLength)
        {
            return value.Length <= maxLength ? value : value[..maxLength];
        }

        public override Task<List<UploadedFile>> GetAllAsync(Expression<Func<UploadedFile, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
