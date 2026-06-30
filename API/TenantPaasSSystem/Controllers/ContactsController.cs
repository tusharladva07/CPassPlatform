using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Contacts;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _service;

        public ContactsController(
            IContactService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult>
            GetAll(
                [FromQuery] string? search)
        {
            return Ok(
                await _service.GetAllAsync(search));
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
                CreateContactRequest request)
        {
            long id =
                await _service.CreateAsync(request);

            return Ok(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult>
            Update(
                long id,
                UpdateContactRequest request)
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
    }
}
