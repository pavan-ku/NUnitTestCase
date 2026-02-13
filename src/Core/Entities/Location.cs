using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Location : AuditableEntity
    {
        public string LocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Phone { get; set; }
        public int BusinessAddressId { get; set; } //fk
        public virtual BusinessAddress Address { get; set; }
        public virtual ICollection<AppointmentSlots> AppointmentSlots { get; set; }
    }
}
