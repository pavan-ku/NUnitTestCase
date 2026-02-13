using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class BusinessAddress : AuditableEntity
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public int StateId { get; set; } //1-Many relation with State Table
        public virtual BusinessStates State { get; set; }//state reference
        //public virtual ReferralRegistration ReferralRegistration { get; set; }  

    }
}
