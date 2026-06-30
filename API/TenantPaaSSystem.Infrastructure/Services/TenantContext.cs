using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class TenantContext : ITenantContext
    {
        private readonly ICurrentUserService _currentUser;

        public TenantContext(
            ICurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }
        public int TenantId
        {
            get
            {
                if (!_currentUser.IsAuthenticated)
                    throw new UnauthorizedAccessException(
                        "Tenant context unavailable.");

                return _currentUser.TenantId;
            }
        }
    }
}
