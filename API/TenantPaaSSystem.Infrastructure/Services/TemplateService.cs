using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.Templates;
using TenantPaaSSystem.Application.Helper;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services;

public class TemplateService : ITemplateService
{
    private readonly ApplicationDbContext _context;

    private readonly ITenantContext _tenantContext;

    public TemplateService(
        ApplicationDbContext context,
        ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<long> CreateAsync(
        CreateTemplateRequest request)
    {
        var exists =
            await _context.MessageTemplate
                .AnyAsync(x =>
                    x.TenantId ==
                    _tenantContext.TenantId &&

                    x.Name ==
                    request.Name);

        if (exists)
        {
            throw new Exception(
                "Template already exists.");
        }

        var template =
            new MessageTemplate
            {
                TenantId =
                    _tenantContext.TenantId,

                Name =
                    request.Name,

                Channel =
                    request.Channel,

                Subject =
                    request.Subject,

                Content =
                    request.Content,

                IsActive = true
            };

        _context.MessageTemplate.Add(template);

        await _context.SaveChangesAsync();

        return template.Id;
    }

    public async Task UpdateAsync(
        long id,
        UpdateTemplateRequest request)
    {
        var template =
            await _context.MessageTemplate
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId);

        if (template == null)
        {
            throw new Exception(
                "Template not found.");
        }

        template.Name =
            request.Name;

        template.Channel =
            request.Channel;

        template.Subject =
            request.Subject;

        template.Content =
            request.Content;

        template.IsActive =
            request.IsActive;

        template.UpdatedAt =
            DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(
        long id)
    {
        var template =
            await _context.MessageTemplate
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId);

        if (template == null)
        {
            throw new Exception(
                "Template not found.");
        }

        _context.MessageTemplate.Remove(template);

        await _context.SaveChangesAsync();
    }

    public async Task<TemplateResponse>
        GetByIdAsync(long id)
    {
        var template =
            await _context.MessageTemplate
                .Where(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId)

                .Select(x =>
                    new TemplateResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Channel = x.Channel,
                        Subject = x.Subject,
                        Content = x.Content,
                        IsActive = x.IsActive
                    })
                .FirstOrDefaultAsync();

        if (template == null)
        {
            throw new Exception(
                "Template not found.");
        }

        return template;
    }

    public async Task<List<TemplateResponse>>
        GetAllAsync()
    {
        return await _context.MessageTemplate
            .Where(x =>
                x.TenantId ==
                _tenantContext.TenantId)

            .OrderBy(x =>
                x.Name)

            .Select(x =>
                new TemplateResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Channel = x.Channel,
                    Subject = x.Subject,
                    Content = x.Content,
                    IsActive = x.IsActive
                })
            .ToListAsync();
    }
    public async Task<TemplatePreviewResponse>
    PreviewAsync(
        TemplatePreviewRequest request)
    {
        var template =
            await _context.MessageTemplate
                .FirstOrDefaultAsync(x =>
                    x.Id == request.TemplateId);

        if (template == null)
        {
            return null;
        }

        var subject =
            template.Subject;

        var content =
            template.Content;

        if (request.ContactId.HasValue)
        {
            var contact =
                await _context.Contacts
                    .FirstOrDefaultAsync(x =>
                        x.Id ==
                        request.ContactId.Value);

            if (contact != null)
            {
                subject = Helper.ReplaceVariables(
                    subject,
                    contact);

                content = Helper.ReplaceVariables(
                    content,
                    contact);
            }
        }

        foreach (var variable
            in request.Variables)
        {
            subject =
                subject.Replace(
                    $"[{variable.Key}]",
                    variable.Value);

            content =
                content.Replace(
                    $"[{variable.Key}]",
                    variable.Value);
        }

        return new TemplatePreviewResponse
        {
            Subject = subject,
            Content = content
        };
    }
}
