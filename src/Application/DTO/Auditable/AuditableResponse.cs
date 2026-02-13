using System.ComponentModel;

namespace Naava.Application.DTO.Auditable
{
    public record AuditableResponse
    {
        public int id { get; set; }
        public Guid createdBy { get; set; }
        public Guid updatedBy { get; set; }
        public DateTime updatedDate { get; set; }
        public DateTime createdDate { get; set; }
        public bool isActive { get; set; }
        [DefaultValue(false)]
        public bool isDeleted { get; set; }
    }
}
