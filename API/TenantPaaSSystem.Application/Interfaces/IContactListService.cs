using Microsoft.AspNetCore.Http;
using TenantPaaSSystem.Application.DTOs.ContactList;
using TenantPaaSSystem.Application.DTOs.Contacts;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IContactListService
    {
        Task<int> CreateAsync(
    CreateContactListRequest request);

        Task<List<ContactListResponse>>
            GetAllAsync();

        Task DeleteAsync(int id);
        Task<ImportResultResponse> ImportAsync(
    int listId,
    IFormFile file);
    }
}
