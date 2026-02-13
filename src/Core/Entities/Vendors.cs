using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Vendors : AuditableEntity
    {
        public string VendorName { get; set; }
        public string OfficePhone { get; set; }
        public string? Fax { get; set; }
        public string VendorEmail { get; set; }
        public string? Website { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public int BusinessAddressId { get; set; }
        public virtual BusinessAddress Address { get; set; }
        public DateTime DateOfAssociation { get; set; }
        public DateTime DateOfLastReview { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Designation { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string ProductList { get; set; }
        public string Services { get; set; }
        public virtual ICollection<VendorPerformance> VendorPerformances { get; set; }
        public virtual ICollection<SupplementaryProductMaster> SupplementaryProductMasters { get; set; }
    }
}
