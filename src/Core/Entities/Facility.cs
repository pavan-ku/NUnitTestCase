using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Facility : AuditableEntity
    {
        public string FacilityName { get; set; }
        public string ShortLable { get; set; }
        public string Mobile { get; set; }
        public string OfficePhone { get; set; }
        public string TaxId { get; set; }
        public string NpiNo { get; set; }
        public string Fax { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public int TenantBasicDetailId { get; set; }
        public virtual TenantBasicDetail TenantBasicDetail { get; set; }//one to many relation with facility

    }
}
