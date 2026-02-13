using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.InsurerDatabase
{
    public record InsurerDatabaseRequest : AuditableRequest
    {
        public string InsurerName { get; set; }
        public string? Abbreviation { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string OfficePhone { get; set; }
        public string? Mobile { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string ServiceName { get; set; }
        public string EMContract { get; set; }
        public string SurgeryContract { get; set; }
        public string CptCode { get; set; }
        public string Rate { get; set; }
        public FileRequestDto? SignedContract { get; set; }
        //public int? ServiceId { get; set; }
    }
}
