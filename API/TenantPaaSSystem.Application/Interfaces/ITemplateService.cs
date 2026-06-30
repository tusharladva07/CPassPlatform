
using TenantPaaSSystem.Application.DTOs.Templates;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface ITemplateService
    {
        Task<long> CreateAsync(
       CreateTemplateRequest request);

        Task UpdateAsync(
            long id,
            UpdateTemplateRequest request);

        Task DeleteAsync(
            long id);

        Task<TemplateResponse>
            GetByIdAsync(long id);

        Task<List<TemplateResponse>>
            GetAllAsync();
        Task<TemplatePreviewResponse>
    PreviewAsync(
        TemplatePreviewRequest request);
    }
}
