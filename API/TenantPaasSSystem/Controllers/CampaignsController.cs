using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Campaigns;
using TenantPaaSSystem.Application.Interfaces;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CampaignsController
    : ControllerBase
{
    private readonly ICampaignService _service;

    public CampaignsController(
        ICampaignService service)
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
            CreateCampaignRequest request)
    {
        long id =
            await _service.CreateAsync(request);

        return Ok(id);
    }

    [HttpPost("{id}/run")]
    public async Task<IActionResult>
        Run(long id)
    {
        await _service.RunAsync(id);

        return Ok(
            "Campaign started successfully.");
    }
}