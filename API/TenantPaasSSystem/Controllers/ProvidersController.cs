using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.ProviderSettings;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/providers")]
    [Authorize(Roles = "SuperAdmin,TenantAdmin")]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviderService _providerService;

        public ProvidersController(
            IProviderService providerService)
        {
            _providerService = providerService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<ProviderResponse> providers =
                await _providerService.GetAllAsync();

            return Ok(providers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            ProviderResponse? provider =
                await _providerService.GetByIdAsync(id);

            return provider is null
                ? NotFound(new
                {
                    message = "Provider not found."
                })
                : Ok(provider);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody]
        CreateProviderRequest request)
        {
            var id =
                await _providerService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                null);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody]
        UpdateProviderRequest request)
        {
            await _providerService.UpdateAsync(
                id,
                request);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            await _providerService.DeleteAsync(id);

            return NoContent();
        }

        [HttpPost("{id:int}/test")]
        public async Task<IActionResult> TestConnection(
            int id)
        {
            var success =
                await _providerService
                    .TestConnectionAsync(id);

            return Ok(new
            {
                success,
                message = success
                    ? "Connection successful."
                    : "Connection failed."
            });
        }
    }
}
