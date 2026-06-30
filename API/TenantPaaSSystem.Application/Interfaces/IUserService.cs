using TenantPaaSSystem.Application.DTOs.Users;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IUserService
    {

        Task<List<UserResponse>> GetAllAsync();

        Task<UserResponse?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateUserRequest request);

        Task UpdateAsync(int id, UpdateUserRequest request);

        Task DeleteAsync(int id);
        Task<List<RoleResponse>> GetRolesAsync();
    }
}
