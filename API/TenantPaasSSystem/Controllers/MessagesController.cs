using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [Authorize(Roles = "TenantAdmin,Developer,SuperAdmin")]
    [ApiController]
    [Route("api/v1/messages")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(
            IMessageService messageService)
        {
            _messageService = messageService;
        }
        [HttpPost("email")]
        public async Task<IActionResult> SendEmail(
               SendEmailRequest request)
        {
            long id =
                await _messageService
                    .SendEmailAsync(request);

            return Ok(new
            {
                messageId = id,
                message = "Email sent successfully."
            });
        }

        [HttpPost("sms")]
        public async Task<IActionResult> SendSms(
            SendSmsRequest request)
        {
            long id =
                await _messageService
                    .SendSmsAsync(request);

            return Ok(new
            {
                messageId = id,
                message = "SMS sent successfully."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var messages =
                await _messageService
                    .GetAllAsync();

            return Ok(messages);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id)
        {
            var message =
                await _messageService
                    .GetByIdAsync(id);

            return message is null
                ? NotFound(new
                {
                    message = "Message not found."
                })
                : Ok(message);
        }
        [HttpGet("{id:long}/logs")]
        public async Task<IActionResult> GetLogs(long id)
        {
            var logs =
                await _messageService
                    .GetLogsAsync(id);

            return Ok(logs);
        }
    }
}
