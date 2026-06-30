using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Applications;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/applications")]
    [Authorize(Policy = "AdminOnly")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _service;

        public ApplicationsController(
            IApplicationService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateApplicationRequest request)
        {
            OperationResult<ApplicationResponse> result = await _service.CreateAsync(request);

            if (result.Success)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Data.Id },
                    result.Data);
            }

            return StatusCode(result.Status, new { result.Message, result.Data });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateApplicationRequest request)
        {
            ApplicationResponse result = await _service.UpdateAsync(id, request);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
    }
}
