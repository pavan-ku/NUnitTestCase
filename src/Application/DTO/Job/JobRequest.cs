using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Job
{
    public record JobRequest : AuditableRequest
    {
        public string jobDescription { get; set; }
        public List<SocialMediaList> SocialMedias { get; set; }
        public int numberOfPositions { get; set; }
        public int numberOfApplicants { get; set; }
    }
    public record SocialMediaList
    {
        public string Name { get; set; }
        public string URL { get; set; }
    }
    //public class SocialMediaClass
    //{
    //    public List<SocialMediaList> List { get; set; }
    //}
}
