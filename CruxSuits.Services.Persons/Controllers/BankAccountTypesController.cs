using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class BankAccountTypesController(IPersonUnitOfWork unitOfWork, IBankAccountTypeService service,
    ILanguageRequestResolver languageRequestResolver)
    : CxControllerBase(unitOfWork)
{
    [HttpGet]
    [ProducesResponseType(typeof(List<BankAccountTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] string? personBaseType, CancellationToken cancellationToken)
    {
        var languageId = await languageRequestResolver.ResolveAsync(Request, cancellationToken);
        return Ok(await service.GetAllAsync(personBaseType, languageId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BankAccountTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var languageId = await languageRequestResolver.ResolveAsync(Request, cancellationToken);
        return Ok(await service.GetByIdAsync(id, languageId, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(BankAccountTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] BankAccountTypeRequest request, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] BankAccountTypeRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        await service.RemoveAsync(id, cancellationToken);
        return NoContent();
    }
}
