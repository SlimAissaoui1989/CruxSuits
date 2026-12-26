using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/AddressTypes/{addressTypeId:int}/names")]
public sealed class AddressTypeNamesController(IPersonUnitOfWork unitOfWork, IAddressTypeNameService service)
    : CxControllerBase(unitOfWork)
{
    [HttpGet]
    [ProducesResponseType(typeof(List<AddressTypeNameResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(int addressTypeId, CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(addressTypeId, cancellationToken));

    [HttpGet("{languageId}")]
    [ProducesResponseType(typeof(AddressTypeNameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int addressTypeId, string languageId, CancellationToken cancellationToken) =>
        Ok(await service.GetByIdAsync(addressTypeId, languageId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(AddressTypeNameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(int addressTypeId, [FromBody] AddressTypeNameRequest request, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(addressTypeId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { addressTypeId, languageId = response.LanguageId }, response);
    }

    [HttpPut("{languageId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int addressTypeId, string languageId, [FromBody] UpdateAddressTypeNameRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(addressTypeId, languageId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{languageId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int addressTypeId, string languageId, CancellationToken cancellationToken)
    {
        await service.RemoveAsync(addressTypeId, languageId, cancellationToken);
        return NoContent();
    }
}
