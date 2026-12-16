using AutoMapper;
using CruxIT.Library;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;

namespace CruxSuits.Services.Persons.Services
{
    public sealed class NaturalPersonService : INaturalPersonService
    {
        private readonly IPersonUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IReferenceDatasClient _referenceDatasClient;

        public NaturalPersonService(IPersonUnitOfWork unitOfWork, IMapper mapper, IReferenceDatasClient referenceDatasClient)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _referenceDatasClient = referenceDatasClient;
        }

        public async Task<List<NaturalPersonResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.NaturalPerson.GetAllAsync<NaturalPersonResponse>(null, cancellationToken);
        }

        public async Task<NaturalPersonResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _unitOfWork.NaturalPerson.GetByIdOrDefaultAsync<NaturalPersonResponse>(id, cancellationToken);
            if (person is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            return person;
        }

        public async Task<NaturalPersonResponse> CreateAsync(NaturalPersonRequest request, CancellationToken cancellationToken = default)
        {
            var person = _mapper.Map<NaturalPerson>(request);

            ValidateBirthDate(person);

            await ValidateReferenceIdsAsync(request.NationalityId, request.BirthLocalityId, cancellationToken);

            NaturalPerson createdPerson = await _unitOfWork.NaturalPerson.AddAsync(person, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<NaturalPersonResponse>(createdPerson);
        }

        public async Task<NaturalPersonResponse> UpdateAsync(Guid id, UpdateNaturalPersonRequest request, CancellationToken cancellationToken = default)
        {
            var existingPerson = await _unitOfWork.NaturalPerson.GetByIdOrDefaultAsync(id, cancellationToken);
            if (existingPerson is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            ValidateBirthDate(request.BirthDate);
            await ValidateReferenceIdsAsync(request.NationalityId, request.BirthLocalityId, cancellationToken);
            _mapper.Map(request, existingPerson);

            NaturalPerson updatedPerson = await _unitOfWork.NaturalPerson.UpdateAsync(existingPerson, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<NaturalPersonResponse>(updatedPerson);
        }

        public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _unitOfWork.NaturalPerson.GetByIdOrDefaultAsync(id, cancellationToken);
            if (person is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            await _unitOfWork.NaturalPerson.RemoveAsync(person, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private void ValidateBirthDate(NaturalPerson person) => ValidateBirthDate(person.BirthDate);

        private void ValidateBirthDate(DateOnly? birthDate)
        {
            if (!BirthDateRule.IsAllowed(birthDate, DateOnly.FromDateTime(DateTime.UtcNow)))
            {
                throw new CxException(CxHttpStatusCode.BadRequest, "Birth date must be earlier than today.");
            }
        }

        private async Task ValidateReferenceIdsAsync(
            string? nationalityId, string? birthLocalityId, CancellationToken cancellationToken)
        {
            if (nationalityId is not null && !await _referenceDatasClient.CountryExistsAsync(nationalityId, cancellationToken))
                throw new CxException(CxHttpStatusCode.BadRequest, $"Nationality '{nationalityId}' does not exist.");

            if (birthLocalityId is not null && !await _referenceDatasClient.LocalityExistsAsync(birthLocalityId, cancellationToken))
                throw new CxException(CxHttpStatusCode.BadRequest, $"Birth locality '{birthLocalityId}' does not exist.");
        }
    }
}
