using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;
using System.ComponentModel;

namespace Naava.Application.DTO.PreOpCompleted
{
    public record PreOpCompletedRequest : AuditableRequest
    {
        public int PreOpbyInsuranceandCareplanId { get; set; }
        [DefaultValue(false)]
        public bool IsCompleted { get; set; }
        public List<FileRequestDto> UploadDocument { get; set; }

    }
}
