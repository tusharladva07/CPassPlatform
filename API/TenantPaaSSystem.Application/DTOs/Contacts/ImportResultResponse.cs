namespace TenantPaaSSystem.Application.DTOs.Contacts
{
    public class ImportResultResponse
    {
        public int TotalRows { get; set; }

        public int Imported { get; set; }

        public int Updated { get; set; }

        public int Skipped { get; set; }

        public List<string> Errors { get; set; }
            = [];
    }
}
