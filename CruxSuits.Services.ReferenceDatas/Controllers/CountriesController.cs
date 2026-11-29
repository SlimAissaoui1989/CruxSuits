using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Services.ReferenceDatas.Services;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CruxSuits.Services.ReferenceDatas.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public sealed class CountriesController : CxControllerBase<ReferenceDataContext, IReferenceDataUnitOfWork>
    {
        private readonly ICountryService _countryService;
        private readonly ILanguageRequestResolver _languageRequestResolver;

        public CountriesController(
            IConfiguration configuration,
            ILogger<CxControllerBase<ReferenceDataContext, IReferenceDataUnitOfWork>> logger,
            IReferenceDataUnitOfWork unitOfWork,
            IMapper mapper,
            ICountryService countryService,
            ILanguageRequestResolver languageRequestResolver)
            : base(configuration, logger, unitOfWork, mapper)
        {
            _countryService = countryService;
            _languageRequestResolver = languageRequestResolver;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<CountryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var languageId = await _languageRequestResolver.ResolveAsync(Request, cancellationToken);
            return Ok(await _countryService.GetAllAsync(languageId, cancellationToken));
        }

        [HttpGet("phone-code-options")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<CountryPhoneCodeResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        public async Task<IActionResult> GetPhoneCodeOptions(CancellationToken cancellationToken)
        {
            var languageId = await _languageRequestResolver.ResolveAsync(Request, cancellationToken);
            return Ok(await _countryService.GetPhoneCodeOptionsAsync(languageId, cancellationToken));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CountryDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken) =>
            Ok(await _countryService.GetByIdAsync(id, cancellationToken));

        [HttpGet("{id}/exists")]
        [Authorize(Policy = "ServiceToService")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> Exists(string id, CancellationToken cancellationToken) =>
            Ok(await _countryService.ExistsAsync(id, cancellationToken));

        [HttpPost]
        [ProducesResponseType(typeof(CountryResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CountryRequest request, CancellationToken cancellationToken)
        {
            var response = await _countryService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateCountryRequest request, CancellationToken cancellationToken)
        {
            await _countryService.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Remove(string id, CancellationToken cancellationToken)
        {
            await _countryService.RemoveAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
