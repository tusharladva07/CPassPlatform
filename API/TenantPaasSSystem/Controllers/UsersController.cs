using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantPaaSSystem.Application.DTOs.Users;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaasSSystem.Api.Controllers;

[Route("api/v1/users")]
[ApiController]
[Authorize(Roles = "SuperAdmin,TenantAdmin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(
        IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<UserResponse> users =
            await _userService.GetAllAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        UserResponse? user =
            await _userService.GetByIdAsync(id);

        return user is null
            ? NotFound(new
            {
                Message = "User not found."
            })
            : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserRequest request)
    {
        var id =
            await _userService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            null);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateUserRequest request)
    {
        await _userService.UpdateAsync(
            id,
            request);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        await _userService.DeleteAsync(id);

        return NoContent();
    }
    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        List<RoleResponse> roles = await _userService.GetRolesAsync();

        return Ok(roles);
    }
}