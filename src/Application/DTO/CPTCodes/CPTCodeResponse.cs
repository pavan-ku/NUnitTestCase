using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.CPTCodes
{
    public record CPTCodeResponse : AuditableResponse
    {
        public string Code { get; set; }
    }
}
