using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.ContactList;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/contact-lists")]
    public class ContactListsController
        : ControllerBase
    {
        private readonly
            IContactListService _service;

        public ContactListsController(
            IContactListService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult>
            GetAll()
        {
            return Ok(
                await _service.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult>
            Create(
                CreateContactListRequest request)
        {
            return Ok(
                await _service.CreateAsync(
                    request));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>
            Delete(int id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
        [HttpPost("{id}/import")]
        public async Task<IActionResult>
    Import(
        int id,
        IFormFile file)
        {
            if (file == null ||
                file.Length == 0)
            {
                return BadRequest(
                    "File is required.");
            }

            var result =
                await _service
                    .ImportAsync(id, file);

            return Ok(result);
        }
    }
}
