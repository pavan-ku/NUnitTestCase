using Naava.Application.DTO.Auditable;
using Naava.Common;

namespace Naava.Application.DTO.AzureFunction
{
    public record TenantIdRequest : AuditableRequest
    {
        public Guid TenantId { get; set; }
        public FilterCondition? filterCondition { get; set; }

    }
}
