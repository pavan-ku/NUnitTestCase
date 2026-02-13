using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.UploadOfferLetter
{
    public record UploadOfferLetterResponse : AuditableResponse
    {
        public int jobId { get; set; }
        public string firstName { get; set; }
        public string? mddileName { get; set; }
        public string lastName { get; set; }
        public DateTime offerDate { get; set; }
        public DateTime dateOfJoining { get; set; }
        public string document { get; set; }
        public bool acceptanceStatus { get; set; }
        public DateTime dateOfAcceptance { get; set; }
        public DateTime confirmedJoingDate { get; set; }
        public string signedDocument { get; set; }
    }
    public record UploadOfferLetterFileResponse : AuditableResponse
    {
        public int jobId { get; set; }
        public string firstName { get; set; }
        public string? mddileName { get; set; }
        public string lastName { get; set; }
        public DateTime offerDate { get; set; }
        public DateTime dateOfJoining { get; set; }
        public List<HireFile> document { get; set; }
        public bool acceptanceStatus { get; set; }
        public DateTime dateOfAcceptance { get; set; }
        public DateTime confirmedJoingDate { get; set; }
        public string signedDocument { get; set; }
    }

}
