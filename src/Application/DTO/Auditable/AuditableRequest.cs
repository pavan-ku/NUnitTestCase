namespace Naava.Application.DTO.Auditable
{
    public record AuditableRequest : IAuditableRequest
    {
        public int id { get; set; }
        public bool isActive { get; set; }

    }
}
