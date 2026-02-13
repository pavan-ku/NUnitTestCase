using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.CPTCodes
{
    public record CPTCodesRequest : AuditableRequest
    {
        public string Code { get; set; }
    }
}
