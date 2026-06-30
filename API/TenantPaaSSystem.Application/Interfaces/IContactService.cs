using TenantPaaSSystem.Application.DTOs.Contacts;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IContactService
    {
        Task<long> CreateAsync(
       CreateContactRequest request);

        Task UpdateAsync(
            long id,
            UpdateContactRequest request);

        Task DeleteAsync(
            long id);

        Task<ContactResponse>
            GetByIdAsync(long id);

        Task<List<ContactResponse>>
            GetAllAsync(string? search);
    }
}
