using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.CommunicationDetail
{
    public record CommunicationDetailRequest : AuditableRequest
    {
        public Phone? Personal1Value { get; set; }
        public Phone? Personal2Value { get; set; }
        public Phone? MobileValue { get; set; }
        public string Email { get; set; }
        public bool OkayToMail { get; set; }
        public string? PrefferedContactOption { get; set; }
        public Guid UserId { get; set; }
    }


}
