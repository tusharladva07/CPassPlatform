namespace TenantPaaSSystem.Application.DTOs.Dashboard
{
    public class DashboardStatsResponse
    {
        public int TotalMessages { get; set; }

        public int MessagesToday { get; set; }

        public int SentMessages { get; set; }

        public int FailedMessages { get; set; }

        public double DeliveryRate { get; set; }

        public int ActiveApplications { get; set; }
    }
}
