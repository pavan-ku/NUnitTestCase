using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class UploadOfferLetter : AuditableEntity
    {
        public int JobId { get; set; }
        public virtual Job Job { get; set; }
        public string FirstName { get; set; }
        public string? MddileName { get; set; }
        public string LastName { get; set; }
        public DateTime OfferDate { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Document { get; set; }
        public bool AcceptanceStatus { get; set; }
        public DateTime DateOfAcceptance { get; set; }
        public DateTime ConfirmedJoingDate { get; set; }
        public string SignedDocument { get; set; }
    }
}
