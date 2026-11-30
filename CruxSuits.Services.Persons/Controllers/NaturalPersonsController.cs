using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.Persons.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public sealed class NaturalPersonsController : CxControllerBase<PersonContext, IPersonUnitOfWork>
    {
        private readonly INaturalPersonService _naturalPersonService;

        public NaturalPersonsController(
            IConfiguration configuration,
            ILogger<CxControllerBase<PersonContext, IPersonUnitOfWork>> logger,
            IPersonUnitOfWork unitOfWork,
            IMapper mapper,
            INaturalPersonService personService)
            : base(configuration, logger, unitOfWork, mapper)
        {
            _naturalPersonService = personService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<NaturalPersonResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
            Ok(await _naturalPersonService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(NaturalPersonResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
            Ok(await _naturalPersonService.GetByIdAsync(id, cancellationToken));

        [HttpPost]
        [ProducesResponseType(typeof(NaturalPersonResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] NaturalPersonRequest request, CancellationToken cancellationToken)
        {
            var response = await _naturalPersonService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNaturalPersonRequest request, CancellationToken cancellationToken)
        {
            await _naturalPersonService.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
        {
            await _naturalPersonService.RemoveAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
