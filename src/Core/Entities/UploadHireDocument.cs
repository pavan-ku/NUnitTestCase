using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class UploadHireDocument : AuditableEntity
    {
        public Guid UserId { get; set; }

        public bool FinalCheck { get; set; }
        [StringLength(300)]
        public string FinalComment { get; set; }

        [StringLength(3000)]
        public string HireDocuments { get; set; }
    }
}
