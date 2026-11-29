using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.Person;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public sealed class PersonsController : CxControllerBase<PersonContext, IPersonUnitOfWork>
    {
        private readonly IPersonService _personService;

        public PersonsController(
            IConfiguration configuration,
            ILogger<CxControllerBase<PersonContext, IPersonUnitOfWork>> logger,
            IPersonUnitOfWork unitOfWork,
            IMapper mapper,
            IPersonService personService)
            : base(configuration, logger, unitOfWork, mapper)
        {
            _personService = personService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PersonResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
            Ok(await _personService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PersonResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
            Ok(await _personService.GetByIdAsync(id, cancellationToken));

        [HttpPost]
        [ProducesResponseType(typeof(PersonResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] PersonRequest request, CancellationToken cancellationToken)
        {
            var response = await _personService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePersonRequest request, CancellationToken cancellationToken)
        {
            await _personService.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
        {
            await _personService.RemoveAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
