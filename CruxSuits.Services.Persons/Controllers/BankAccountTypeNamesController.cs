using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/BankAccountTypes/{bankAccountTypeId:int}/names")]
public sealed class BankAccountTypeNamesController(IPersonUnitOfWork unitOfWork, IBankAccountTypeNameService service)
    : CxControllerBase(unitOfWork)
{
    [HttpGet]
    [ProducesResponseType(typeof(List<BankAccountTypeNameResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(int bankAccountTypeId, CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(bankAccountTypeId, cancellationToken));

    [HttpGet("{languageId}")]
    [ProducesResponseType(typeof(BankAccountTypeNameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int bankAccountTypeId, string languageId, CancellationToken cancellationToken) =>
        Ok(await service.GetByIdAsync(bankAccountTypeId, languageId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(BankAccountTypeNameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(int bankAccountTypeId, [FromBody] BankAccountTypeNameRequest request, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(bankAccountTypeId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { bankAccountTypeId, languageId = response.LanguageId }, response);
    }

    [HttpPut("{languageId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int bankAccountTypeId, string languageId, [FromBody] UpdateBankAccountTypeNameRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(bankAccountTypeId, languageId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{languageId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int bankAccountTypeId, string languageId, CancellationToken cancellationToken)
    {
        await service.RemoveAsync(bankAccountTypeId, languageId, cancellationToken);
        return NoContent();
    }
}
