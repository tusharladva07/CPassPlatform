using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Auth;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            RegisterResponse result =
                await _authService.RegisterAsync(request);

            return CreatedAtAction(
                nameof(Register),
                new { id = result.Id },
                result);
        }

        [HttpPost]
        public async Task<IActionResult> Login(
            LoginRequest request)
        {
            LoginResponse result =
                await _authService.LoginAsync(request);

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Refresh(
    RefreshTokenRequest request)
        {
            RefreshTokenResponse response =
                await _authService.RefreshTokenAsync(request);

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Logout(
    LogoutRequest request)
        {
            await _authService.LogoutAsync(request);

            return NoContent();
        }
    }
}
