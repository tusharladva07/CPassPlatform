using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Templates;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateService _service;

    public TemplatesController(
        ITemplateService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(
            await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult>
        GetById(long id)
    {
        return Ok(
            await _service.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult>
        Create(
            CreateTemplateRequest request)
    {
        long id =
            await _service.CreateAsync(request);

        return Ok(id);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult>
        Update(
            long id,
            UpdateTemplateRequest request)
    {
        await _service.UpdateAsync(
            id,
            request);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        Delete(long id)
    {
        await _service.DeleteAsync(id);

        return NoContent();
    }
    [HttpPost("preview")]
    public async Task<IActionResult>
    Preview(
        TemplatePreviewRequest request)
    {
        return Ok(
            await _service
                .PreviewAsync(request));
    }
}