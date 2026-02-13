using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Facility
{
    public record FacilityResponse : AuditableResponse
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

    }
}
