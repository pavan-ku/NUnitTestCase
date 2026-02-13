using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SuperBill
{
    public record SuperBillRequest : AuditableRequest
    {
        public Guid UserId { get; set; }

    }
}
