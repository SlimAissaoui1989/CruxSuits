using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class OrganisationsController : CxControllerBase<PersonContext, IPersonUnitOfWork>
{
    private readonly IOrganisationService _organisationService;

    public OrganisationsController(
        IConfiguration configuration,
        ILogger<CxControllerBase<PersonContext, IPersonUnitOfWork>> logger,
        IPersonUnitOfWork unitOfWork,
        IMapper mapper,
        IOrganisationService organisationService)
        : base(configuration, logger, unitOfWork, mapper)
    {
        _organisationService = organisationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<OrganisationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await _organisationService.GetAllAsync(cancellationToken));

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrganisationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await _organisationService.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(OrganisationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] OrganisationRequest request, CancellationToken cancellationToken)
    {
        var response = await _organisationService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrganisationRequest request, CancellationToken cancellationToken)
    {
        await _organisationService.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        await _organisationService.RemoveAsync(id, cancellationToken);
        return NoContent();
    }
}
