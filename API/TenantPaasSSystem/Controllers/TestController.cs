using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaasSSystem.Api.Controllers
{
    [Route("api/v1/test/[action]")]
    [ApiController]
    [Authorize]
    public class TestController : ControllerBase
    {
        private readonly ITenantContext _tenantContext;
        private readonly ICurrentUserService _currentUser;
        private readonly ApplicationDbContext _context;

        public TestController(ITenantContext tenantContext, ICurrentUserService currentUser, ApplicationDbContext context)
        {
            _tenantContext = tenantContext;
            _currentUser = currentUser;
            _context = context;
        }
        [HttpGet]
        public IActionResult Me()
        {
            return Ok(new
            {
                _currentUser.UserId,
                _tenantContext.TenantId,
                _currentUser.Roles
            });
        }
        [Authorize]
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(x => new
                {
                    x.Id,
                    x.Email,
                    x.TenantId
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
