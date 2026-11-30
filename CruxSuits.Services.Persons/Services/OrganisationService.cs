using AutoMapper;
using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.Organisation;

namespace CruxSuits.Services.Persons.Services;

public sealed class OrganisationService : IOrganisationService
{
    private readonly IPersonUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrganisationService(IPersonUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public Task<List<OrganisationResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _unitOfWork.Organisation.GetAllAsync<OrganisationResponse>(null, cancellationToken);

    public async Task<OrganisationResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var organisation = await _unitOfWork.Organisation
            .GetByIdOrDefaultAsync<OrganisationResponse>(id, cancellationToken);
        return organisation ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    public async Task<OrganisationResponse> CreateAsync(
        OrganisationRequest request, CancellationToken cancellationToken = default)
    {
        var organisation = _mapper.Map<Organisation>(request);
        var createdOrganisation = await _unitOfWork.Organisation.AddAsync(organisation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<OrganisationResponse>(createdOrganisation);
    }

    public async Task<OrganisationResponse> UpdateAsync(
        Guid id, UpdateOrganisationRequest request, CancellationToken cancellationToken = default)
    {
        var existingOrganisation = await _unitOfWork.Organisation.GetByIdOrDefaultAsync(id, cancellationToken);
        if (existingOrganisation is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        _mapper.Map(request, existingOrganisation);
        var updatedOrganisation = await _unitOfWork.Organisation.UpdateAsync(existingOrganisation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<OrganisationResponse>(updatedOrganisation);
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var organisation = await _unitOfWork.Organisation.GetByIdOrDefaultAsync(id, cancellationToken);
        if (organisation is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        await _unitOfWork.Organisation.RemoveAsync(organisation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
