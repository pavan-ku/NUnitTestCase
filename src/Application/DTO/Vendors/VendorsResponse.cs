using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BusinessAddress;

namespace Naava.Application.DTO.Vendors
{
    public record VendorsResponse : AuditableResponse
    {
        public string VendorName { get; set; }
        public string OfficePhone { get; set; }
        public string? Fax { get; set; }
        public string VendorEmail { get; set; }
        public string? Website { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public DateTime DateOfAssociation { get; set; }
        public DateTime DateOfLastReview { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<ProductList> ProductList { get; set; }
        public List<Services> Services { get; set; }
        public BusinessAddressResponse Address { get; set; }
    }
}
