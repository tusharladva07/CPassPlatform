using TenantPaaSSystem.Application.DTOs.ProviderSettings;

namespace TenantPaaSSystem.Application.DTOs.Applications
{
    public class ApplicationResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public string Slug { get; set; }

        public List<string> Scopes { get; set; }

        public DateTime CreatedAt { get; set; }
        public List<ApplicationProviderResponse>Providers{ get; set; }= new();
    }
}
