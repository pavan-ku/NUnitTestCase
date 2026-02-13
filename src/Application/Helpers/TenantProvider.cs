using Microsoft.AspNetCore.Http;

namespace Naava.Application.Helpers
{
    public sealed class TenantProvider
    {
        private const string TenantIdHeaderName = "X-TenantId";

        private readonly IHttpContextAccessor _httpContextAccessor;
        //private readonly TenantSettings _tenantSettings;

        public TenantProvider(
            IHttpContextAccessor httpContextAccessor)
        // IOptions<TenantSettings> tenantsOptions)
        {
            _httpContextAccessor = httpContextAccessor;
            //_tenants = tenantsOptions.Value;
        }

        public string TenantId => _httpContextAccessor
            .HttpContext
            .Request
            .Headers[TenantIdHeaderName];

        public string GetConnectionString()
        {
            return "a";
            //_tenantSettings.Tenants.Single(t => t.Id == TenantId);
        }
    }
}
