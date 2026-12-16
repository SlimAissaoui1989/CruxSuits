using CruxIT.Library.Exceptions;
using AutoMapper;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Files.DTOs;
using CruxSuits.Shared.DTOs.Files;
using CruxSuits.Services.Files.Domain;

namespace CruxSuits.Services.Files.Services
{
    public class UploadedFileService : IUploadedFileService
    {
        private readonly IFilesUnitOfWork _unitofwork;
        private readonly IMapper _mapper;

        public UploadedFileService(IFilesUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitofwork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UploadFileResponse> UploadAsync(
            UploadFileRequest request,
            CancellationToken cancellationToken = default)
        {
            var file = request.File;

            await using var inputStream = file.OpenReadStream();
            using var contentStream = new MemoryStream();
            await inputStream.CopyToAsync(contentStream, cancellationToken);

            var uploadedFile = _mapper.Map<UploadedFile>(request);
            uploadedFile.Content = contentStream.ToArray();
            UploadedFileRules.RequireContent(uploadedFile.Content);

            var savedFile = await _unitofwork.UploadedFile.AddAsync(uploadedFile, cancellationToken);
            await _unitofwork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UploadFileResponse>(savedFile);
        }

        public async Task<FileDownloadResult> DownloadAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var uploadedFile = await _unitofwork.UploadedFile.GetPublicForDownloadAsync(id, cancellationToken);
            if (uploadedFile is null)
            {
                throw new CxException(CxHttpStatusCode.NotFound);
            }

            return new FileDownloadResult(
                new MemoryStream(uploadedFile.Content!, writable: false),
                uploadedFile.FileType,
                uploadedFile.OriginalFileName);
        }

        public async Task<FileDownloadResult> DownloadPrivateAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var uploadedFile = await _unitofwork.UploadedFile.GetPrivateForDownloadAsync(id, cancellationToken);
            if (uploadedFile is null)
            {
                throw new CxException(CxHttpStatusCode.NotFound);
            }

            return new FileDownloadResult(
                new MemoryStream(uploadedFile.Content!, writable: false),
                uploadedFile.FileType,
                uploadedFile.OriginalFileName);
        }

        public async Task<UploadFileResponse> UpdateAsync(
            Guid id,
            UpdateFileRequest request,
            CancellationToken cancellationToken = default)
        {
            UploadedFile? existingEntity = await _unitofwork.UploadedFile.GetByIdOrDefaultAsync(id);
            if (existingEntity is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            var mergingEntity = _mapper.Map<UploadedFile>(request);
            mergingEntity.Id = existingEntity.Id;

            var updatedFile = await _unitofwork.UploadedFile.UpdateAsync(mergingEntity, cancellationToken);
            await _unitofwork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UploadFileResponse>(updatedFile);
        }

        public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            UploadedFile? entity = await _unitofwork.UploadedFile.GetByIdOrDefaultAsync(id);
            if (entity is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            await _unitofwork.UploadedFile.RemoveAsync(entity, cancellationToken);

            await _unitofwork.SaveChangesAsync(cancellationToken);
        }
    }
}
