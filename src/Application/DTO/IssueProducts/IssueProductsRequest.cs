using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.IssueProducts
{
    public record IssueProductsRequest : AuditableRequest
    {
        public List<SupplementaryProductslist> SupplementaryProducts { get; set; }
        public DateTime IssueDate { get; set; }
        public Guid UserId { get; set; }

    }
    public record SupplementaryProductslist
    {
        public string ProductName { get; set; }
        public double? Discount { get; set; }
    }
}
