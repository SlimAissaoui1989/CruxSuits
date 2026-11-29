using AutoMapper;
using CruxIT.Library;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.Person;

namespace CruxSuits.Services.Persons.Services
{
    public sealed class PersonService : IPersonService
    {
        private readonly IPersonUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IReferenceDatasClient _referenceDatasClient;

        public PersonService(IPersonUnitOfWork unitOfWork, IMapper mapper, IReferenceDatasClient referenceDatasClient)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _referenceDatasClient = referenceDatasClient;
        }

        public async Task<List<PersonResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Person.GetAllAsync<PersonResponse>(null, cancellationToken);
        }

        public async Task<PersonResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _unitOfWork.Person.GetByIdOrDefaultAsync<PersonResponse>(id, cancellationToken);
            if (person is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            return person;
        }

        public async Task<PersonResponse> CreateAsync(PersonRequest request, CancellationToken cancellationToken = default)
        {
            var person = _mapper.Map<Person>(request);

            ValidateBirthDate(person);

            await ValidateReferenceIdsAsync(request.NationalityId, request.BirthLocalityId, cancellationToken);

            Person createdPerson = await _unitOfWork.Person.AddAsync(person, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<PersonResponse>(createdPerson);
        }

        public async Task<PersonResponse> UpdateAsync(Guid id, UpdatePersonRequest request, CancellationToken cancellationToken = default)
        {
            var existingPerson = await _unitOfWork.Person.GetByIdOrDefaultAsync(id, cancellationToken);
            if (existingPerson is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            await ValidateReferenceIdsAsync(request.NationalityId, request.BirthLocalityId, cancellationToken);
            _mapper.Map(request, existingPerson);

            ValidateBirthDate(existingPerson);

            Person updatedPerson = await _unitOfWork.Person.UpdateAsync(existingPerson, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<PersonResponse>(updatedPerson);
        }

        public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _unitOfWork.Person.GetByIdOrDefaultAsync(id, cancellationToken);
            if (person is null)
                throw new CxException(CxHttpStatusCode.NotFound);

            await _unitOfWork.Person.RemoveAsync(person, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private void ValidateBirthDate(Person person)
        {
            if (person.BirthDate is { } birthDate && birthDate >= DateOnly.FromDateTime(DateTime.UtcNow))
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
