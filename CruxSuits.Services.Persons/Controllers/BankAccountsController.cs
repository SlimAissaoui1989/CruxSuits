using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/{personBaseType:regex(^(Persons|organisations)$)}/{personBaseId:guid}/BankAccounts")]
public sealed class BankAccountsController(IPersonUnitOfWork unitOfWork, IBankAccountService service)
    : CxControllerBase(unitOfWork)
{
    [HttpGet]
    [ProducesResponseType(typeof(List<BankAccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(string personBaseType, Guid personBaseId, CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(personBaseType, personBaseId, cancellationToken));

    [HttpGet("{bankAccountId:int}")]
    [ProducesResponseType(typeof(BankAccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken) =>
        Ok(await service.GetByIdAsync(personBaseType, personBaseId, bankAccountId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(BankAccountResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(string personBaseType, Guid personBaseId, [FromBody] BankAccountRequest request, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(personBaseType, personBaseId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { personBaseType, personBaseId, bankAccountId = response.Id }, response);
    }

    [HttpPut("{bankAccountId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string personBaseType, Guid personBaseId, int bankAccountId, [FromBody] BankAccountRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(personBaseType, personBaseId, bankAccountId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{bankAccountId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken)
    {
        await service.RemoveAsync(personBaseType, personBaseId, bankAccountId, cancellationToken);
        return NoContent();
    }
}
