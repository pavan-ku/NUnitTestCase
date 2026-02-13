using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Specialitylist
{
    public record SpecialitylistResponse : AuditableResponse
    {
        public string name { get; set; }
    }
}
