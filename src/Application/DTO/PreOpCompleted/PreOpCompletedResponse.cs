using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;

namespace Naava.Application.DTO.PreOpCompleted
{
    public record PreOpCompletedResponse : AuditableResponse
    {
        public int PreOpbyInsuranceandCareplanId { get; set; }
        public bool IsCompleted { get; set; }
        public string UploadDocument { get; set; }

        public PreOpbyInsuranceandCareplanResponse PreOpbyInsuranceandCareplan { get; set; }
    }
}
