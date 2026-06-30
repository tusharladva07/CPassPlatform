using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.ApiKeys;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/applications/{applicationId}/api-keys")]
    [Authorize(Policy = "AdminOnly")]
    public class ApiKeysController : ControllerBase
    {
        private readonly IApiKeyService _service;

        public ApiKeysController(IApiKeyService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Generate(
       int applicationId,
       CreateApiKeyRequest request)
        {
            try
            {

                ApiKeyResponse result = await _service.GenerateAsync(
                applicationId,
                request);

                return Created(string.Empty, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(int applicationId)
        {
            return Ok(
                await _service.GetByApplicationAsync(applicationId));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Revoke(int id)
        {
            await _service.RevokeAsync(id);

            return NoContent();
        }
    }
}
