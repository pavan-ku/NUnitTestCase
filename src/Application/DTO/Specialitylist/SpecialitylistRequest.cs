

using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Specialitylist
{
    public record SpecialitylistRequest : AuditableRequest
    {
        public string Name { get; set; }

    }
}
