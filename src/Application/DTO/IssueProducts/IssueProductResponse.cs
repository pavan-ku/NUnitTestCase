using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.IssueProducts
{
    public record IssueProductResponse : AuditableResponse
    {
        public List<SupplementaryProductslist> SupplementaryProducts { get; set; }
        public DateTime IssueDate { get; set; }
        public Guid UserId { get; set; }
        public UserResponse User { get; set; }



    }

}
