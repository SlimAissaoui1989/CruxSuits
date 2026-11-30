using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Shared.DTOs.Persons.Address;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/{personBaseType:regex(^(Persons|organisations)$)}/{personBaseId:guid}/Addresses")]
public sealed class AddressesController(
    IConfiguration configuration,
    ILogger<CxControllerBase<PersonContext, IPersonUnitOfWork>> logger,
    IPersonUnitOfWork unitOfWork,
    IMapper mapper,
    IAddressService service, ILanguageRequestResolver languageRequestResolver) : CxControllerBase<PersonContext, IPersonUnitOfWork>(configuration, logger, unitOfWork, mapper)
{
    [HttpGet]
    [ProducesResponseType(typeof(List<AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(string personBaseType, Guid personBaseId, CancellationToken cancellationToken)
    {
        var languageId = await languageRequestResolver.ResolveAsync(Request, cancellationToken);
        return Ok(await service.GetAllAsync(personBaseType, personBaseId, languageId, cancellationToken));
    }

    [HttpGet("{addressId:int}")]
    [ProducesResponseType(typeof(AddressResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string personBaseType, Guid personBaseId, int addressId, CancellationToken cancellationToken)
    {
        var languageId = await languageRequestResolver.ResolveAsync(Request, cancellationToken);
        return Ok(await service.GetByIdAsync(personBaseType, personBaseId, addressId, languageId, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AddressResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(string personBaseType, Guid personBaseId, [FromBody] AddressRequest request, CancellationToken cancellationToken)
    {
        var languageId = await languageRequestResolver.ResolveAsync(Request, cancellationToken);
        var response = await service.CreateAsync(personBaseType, personBaseId, request, languageId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { personBaseType, personBaseId, addressId = response.Id }, response);
    }

    [HttpPut("{addressId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string personBaseType, Guid personBaseId, int addressId, [FromBody] UpdateAddressRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(personBaseType, personBaseId, addressId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{addressId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(string personBaseType, Guid personBaseId, int addressId, CancellationToken cancellationToken)
    {
        await service.RemoveAsync(personBaseType, personBaseId, addressId, cancellationToken);
        return NoContent();
    }
}
