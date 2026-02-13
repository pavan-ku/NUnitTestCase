using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Job
{
    public record JobResponse : AuditableResponse
    {
        public string jobDescription { get; set; }
        public List<SocialMediaList> SocialMedias { get; set; }
        public int numberOfPositions { get; set; }
        public int numberOfApplicants { get; set; }
    }
}
