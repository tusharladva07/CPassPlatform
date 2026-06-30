using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.Contacts;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        private readonly ITenantContext _tenantContext;

        public ContactService(
            ApplicationDbContext context,
            ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        public async Task<long> CreateAsync(
            CreateContactRequest request)
        {
            var exists =
                await _context.Contacts
                    .AnyAsync(x =>
                        x.TenantId ==
                        _tenantContext.TenantId &&

                        x.Email ==
                        request.Email);

            if (exists)
            {
                throw new Exception(
                    "Contact already exists.");
            }

            var contact = new Contact
            {
                TenantId =
                    _tenantContext.TenantId,

                Name =
                    request.Name,

                Email =
                    request.Email,

                PhoneNumber =
                    request.PhoneNumber,

                Tags =
                    request.Tags,

                IsActive = true
            };

            _context.Contacts.Add(contact);

            await _context.SaveChangesAsync();

            return contact.Id;
        }

        public async Task UpdateAsync(
            long id,
            UpdateContactRequest request)
        {
            var contact =
                await _context.Contacts
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.TenantId ==
                        _tenantContext.TenantId);

            if (contact == null)
            {
                throw new Exception(
                    "Contact not found.");
            }

            contact.Name =
                request.Name;

            contact.Email =
                request.Email;

            contact.PhoneNumber =
                request.PhoneNumber;

            contact.Tags =
                request.Tags;

            contact.IsActive =
                request.IsActive;

            contact.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(
            long id)
        {
            var contact =
                await _context.Contacts
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.TenantId ==
                        _tenantContext.TenantId);

            if (contact == null)
            {
                throw new Exception(
                    "Contact not found.");
            }

            _context.Contacts.Remove(contact);

            await _context.SaveChangesAsync();
        }

        public async Task<ContactResponse>
            GetByIdAsync(long id)
        {
            var contact =
                await _context.Contacts
                    .Where(x =>
                        x.Id == id &&
                        x.TenantId ==
                        _tenantContext.TenantId)

                    .Select(x =>
                        new ContactResponse
                        {
                            Id = x.Id,
                            Name = x.Name,
                            Email = x.Email,
                            PhoneNumber = x.PhoneNumber,
                            Tags = x.Tags,
                            IsActive = x.IsActive
                        })
                    .FirstOrDefaultAsync();

            if (contact == null)
            {
                throw new Exception(
                    "Contact not found.");
            }

            return contact;
        }

        public async Task<List<ContactResponse>>
            GetAllAsync(string? search)
        {
            var query =
                _context.Contacts
                    .Where(x =>
                        x.TenantId ==
                        _tenantContext.TenantId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.PhoneNumber.Contains(search));
            }

            return await query
                .OrderBy(x => x.Name)
                .Select(x =>
                    new ContactResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Email = x.Email,
                        PhoneNumber = x.PhoneNumber,
                        Tags = x.Tags,
                        IsActive = x.IsActive
                    })
                .ToListAsync();
        }
    }
}
