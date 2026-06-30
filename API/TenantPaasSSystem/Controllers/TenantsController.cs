using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Tenant;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin/tenants")]
    [Authorize(Roles = "SuperAdmin")]
    public class TenantsController : ControllerBase
    {
        private readonly ITenantManagementService _tenantService;

        public TenantsController(
            ITenantManagementService tenantService)
        {
            _tenantService = tenantService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            OperationResult<List<TenantResponse>> result =
                await _tenantService.GetAllAsync();

            if (!result.Success)
            {
                return StatusCode(result.Status, new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                data = result.Data
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            OperationResult<TenantResponse> result =
                await _tenantService.GetByIdAsync(id);

            if (!result.Success)
            {
                return StatusCode(result.Status, new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                data = result.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTenantRequest request)
        {
            OperationResult<int> result =
                await _tenantService.CreateAsync(request);

            if (!result.Success)
            {
                return StatusCode(result.Status, new
                {
                    message = result.Message
                });
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data },
                new
                {
                    message = result.Message,
                    id = result.Data
                });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTenantRequest request)
        {
            OperationResult result =
                await _tenantService.UpdateAsync(
                    id,
                    request);

            return !result.Success
                ? StatusCode(result.Status, new
                {
                    message = result.Message
                })
                : NoContent();
        }

        [HttpPatch("{id:int}/disable")]
        public async Task<IActionResult> Disable(
            int id)
        {
            OperationResult result =
                await _tenantService.DisableAsync(id);

            return !result.Success
                ? StatusCode(result.Status, new
                {
                    message = result.Message
                })
                : NoContent();
        }

    }
}
