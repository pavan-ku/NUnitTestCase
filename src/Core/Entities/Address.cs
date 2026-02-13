using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Address : AuditableEntity
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public int StateId { get; set; } //1-Many relation with State Table
        public virtual States State { get; set; }//state reference
        public Guid UserId { get; set; }
        public virtual UserAddress UserAddress { get; }

    }
}
