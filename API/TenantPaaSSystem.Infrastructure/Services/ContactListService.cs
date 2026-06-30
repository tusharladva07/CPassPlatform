using CsvHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TenantPaaSSystem.Application.DTOs.ContactList;
using TenantPaaSSystem.Application.DTOs.Contacts;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ContactListService: IContactListService
    {
        private readonly ApplicationDbContext _context;

        private readonly ITenantContext _tenantContext;

        public ContactListService(
            ApplicationDbContext context,
            ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        public async Task<int> CreateAsync(
            CreateContactListRequest request)
        {
            var entity =
                new ContactList
                {
                    TenantId =
                        _tenantContext.TenantId,

                    Name =
                        request.Name,

                    Description =
                        request.Description
                };

            _context.ContactLists
                .Add(entity);

            await _context.SaveChangesAsync();

            foreach (var id in request.ContactIds)
            {
                _context.ContactListMembers
                    .Add(
                        new ContactListMember
                        {
                            ContactListId =
                                entity.Id,

                            ContactId = id
                        });
            }

            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task<
            List<ContactListResponse>>
            GetAllAsync()
        {
            return await _context.ContactLists
                .Where(x =>
                    x.TenantId ==
                    _tenantContext.TenantId)

                .Select(x =>
                    new ContactListResponse
                    {
                        Id = x.Id,

                        Name = x.Name,

                        Description =
                            x.Description,

                        TotalContacts =
                            x.Members.Count
                    })
                .ToListAsync();
        }

        public async Task DeleteAsync(
            int id)
        {
            var entity =
                await _context.ContactLists
                    .FindAsync(id);

            if (entity == null)
            {
                throw new Exception(
                    "Contact list not found.");
            }

            _context.ContactLists
                .Remove(entity);

            await _context.SaveChangesAsync();
        }
        public async Task<ImportResultResponse>
    ImportAsync(
        int listId,
        IFormFile file)
        {
            try
            {

                var result =
                    new ImportResultResponse();

                var list =
                    await _context.ContactLists
                        .FirstOrDefaultAsync(x =>
                            x.Id == listId &&
                            x.TenantId ==
                            _tenantContext.TenantId);

                if (list == null)
                {
                    throw new Exception(
                        "Contact list not found.");
                }

                using var reader =
                    new StreamReader(
                        file.OpenReadStream());

                using var csv =
                    new CsvReader(
                        reader,
                        CultureInfo.InvariantCulture);

                var rows =
                    csv.GetRecords<ContactImportRow>()
                        .ToList();

                result.TotalRows = rows.Count;

                foreach (var row in rows)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(
                            row.Email))
                        {
                            result.Skipped++;

                            result.Errors.Add(
                                $"Missing email: {row.FirstName}");

                            continue;
                        }

                        var existingContact =
                            await _context.Contacts
                                .FirstOrDefaultAsync(x =>
                                    x.TenantId ==
                                    _tenantContext.TenantId
                                    &&
                                    x.Email ==
                                    row.Email);

                        if (existingContact == null)
                        {
                            var contact =
                                new Contact
                                {
                                    TenantId =
                                        _tenantContext.TenantId,

                                    Email =
                                        row.Email,

                                    PhoneNumber =
                                        row.Phone,

                                    Name = row.FirstName + row.LastName,

                                };

                            _context.Contacts.Add(contact);

                            await _context.SaveChangesAsync();

                            existingContact = contact;

                            result.Imported++;
                        }
                        else
                        {
                            existingContact.PhoneNumber =
                                row.Phone;

                            existingContact.Name =
                                row.FirstName + row.LastName;



                            result.Updated++;
                        }

                        var alreadyExists =
                            await _context
                                .ContactListMembers
                                .AnyAsync(x =>
                                    x.ContactListId ==
                                    listId
                                    &&
                                    x.ContactId ==
                                    existingContact.Id);

                        if (!alreadyExists)
                        {
                            _context.ContactListMembers
                                .Add(
                                    new ContactListMember
                                    {
                                        ContactListId =
                                            listId,

                                        ContactId =
                                            existingContact.Id
                                    });
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Skipped++;

                        result.Errors.Add(
                            ex.Message);
                    }
                }

                await _context.SaveChangesAsync();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }
    }
}
