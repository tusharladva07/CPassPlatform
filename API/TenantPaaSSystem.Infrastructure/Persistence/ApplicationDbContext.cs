using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence
{
    public class ApplicationDbContext:DbContext
    {
        private readonly ITenantContext? _tenantContext;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantContext? tenantContext = null) : base(options)
        {
            _tenantContext = tenantContext;
        }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<RefreshTokens> RefreshTokens { get; set; }
        public DbSet<Applications> Applications { get; set; }
        public DbSet<ApplicationApiKey> ApplicationApiKeys { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageLogs> MessageLogs { get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<ProviderSetting> ProviderSettings { get; set; }
        public DbSet<ApplicationProvider> ApplicationProviders { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<MessageTemplate> MessageTemplate { get; set; }
        public DbSet<Campaign>Campaigns { get; set; }

        public DbSet<CampaignContact>CampaignContacts { get; set; }
        public DbSet<ContactList> ContactLists { get; set; }

        public DbSet<ContactListMember>ContactListMembers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Roles>().Property(x => x.Id).ValueGeneratedNever(); //default roles
            modelBuilder.Entity<Applications>().HasQueryFilter(x => !x.IsDeleted); //global query filter
            modelBuilder.Entity<Users>().HasOne(x => x.Tenant).WithMany(x => x.Users)
                .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Applications>().HasOne(x => x.Tenant)
            .WithMany(x => x.Applications).HasForeignKey(x => x.TenantId)
           .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Provider>().HasOne(x => x.Tenant).WithMany(x => x.Providers)
           .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>().HasOne(x => x.Tenant).WithMany(x => x.Messages)
           .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
