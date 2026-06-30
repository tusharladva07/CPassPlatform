using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.Campaigns;
using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.DTOs.Messages;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services;

public class CampaignService : ICampaignService
{
    private readonly ApplicationDbContext _context;

    private readonly ITenantContext _tenantContext;

    private readonly IMessageService _messageService;

    public CampaignService(
        ApplicationDbContext context,
        ITenantContext tenantContext,
        IMessageService messageService)
    {
        _context = context;
        _tenantContext = tenantContext;
        _messageService = messageService;
    }

    public async Task<long> CreateAsync(
        CreateCampaignRequest request)
    {
        var campaign = new Campaign
        {
            TenantId =
                _tenantContext.TenantId,

            Name =
                request.Name,

            ApplicationId =
                request.ApplicationId,

            TemplateId =
                request.TemplateId,

            Channel =
                request.Channel,

            Status =
                CampaignStatus.Draft
        };

        _context.Campaigns.Add(campaign);

        await _context.SaveChangesAsync();

        foreach (var contactId in request.ContactIds)
        {
            _context.CampaignContacts.Add(
                new CampaignContact
                {
                    CampaignId =
                        campaign.Id,

                    ContactId =
                        contactId
                });
        }

        await _context.SaveChangesAsync();

        return campaign.Id;
    }

    public async Task RunAsync(long id)
    {
        var campaign =
            await _context.Campaigns
                .Include(x => x.Template)
                .Include(x => x.Application)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId);

        if (campaign == null)
        {
            throw new Exception(
                "Campaign not found.");
        }

        var contacts =
            await _context.CampaignContacts
                .Include(x => x.Contact)
                .Where(x =>
                    x.CampaignId == id)
                .ToListAsync();

        campaign.Status =
            CampaignStatus.Running;

        await _context.SaveChangesAsync();

        try
        {
            foreach (var item in contacts)
            {
                try
                {
                    var content =
                        ReplaceVariables(
                            campaign.Template.Content,
                            item.Contact);

                    if (campaign.Channel ==
                        MessageChannel.Email)
                    {
                        await _messageService
                            .SendEmailAsync(
                                new SendEmailRequest
                                {
                                    ApplicationId =
                                        campaign.ApplicationId,

                                    To =
                                        item.Contact.Email,

                                    Subject =
                                        ReplaceVariables(
                                            campaign.Template.Subject,
                                            item.Contact),

                                    Body =
                                        content
                                });
                    }
                    else
                    {
                        await _messageService
                            .SendSmsAsync(
                                new SendSmsRequest
                                {
                                    ApplicationId =
                                        campaign.ApplicationId,

                                    To =
                                        item.Contact.PhoneNumber,

                                    Message =
                                        content
                                });
                    }

                    item.IsSent = true;

                    item.SentAt =
                        DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    item.ErrorMessage =
                        ex.Message;
                }
            }

            campaign.Status =
                CampaignStatus.Completed;

            campaign.CompletedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
        catch
        {
            campaign.Status =
                CampaignStatus.Failed;

            await _context.SaveChangesAsync();

            throw;
        }
    }

    public async Task<List<CampaignResponse>>
        GetAllAsync()
    {
        return await _context.Campaigns
            .Where(x =>
                x.TenantId ==
                _tenantContext.TenantId)

            .Select(x =>
                new CampaignResponse
                {
                    Id = x.Id,

                    Name = x.Name,

                    TemplateName =
                        x.Template.Name,

                    TotalContacts =
                        x.CampaignContacts.Count,

                    Status =
                        x.Status,

                    CreatedAt =
                        x.CreatedAt
                })
            .ToListAsync();
    }

    public async Task<CampaignResponse>
        GetByIdAsync(long id)
    {
        var campaign =
            await _context.Campaigns
                .Where(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId)

                .Select(x =>
                    new CampaignResponse
                    {
                        Id = x.Id,

                        Name = x.Name,

                        TemplateName =
                            x.Template.Name,

                        TotalContacts =
                            x.CampaignContacts.Count,

                        Status =
                            x.Status,

                        CreatedAt =
                            x.CreatedAt
                    })
                .FirstOrDefaultAsync();

        if (campaign == null)
        {
            throw new Exception(
                "Campaign not found.");
        }

        return campaign;
    }

    private static string ReplaceVariables(
        string template,
        Contact contact)
    {
        return template
            .Replace(
                "{{name}}",
                contact.Name)

            .Replace(
                "{{email}}",
                contact.Email)

            .Replace(
                "{{phone}}",
                contact.PhoneNumber);
    }
}