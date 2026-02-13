using Naava.Core.Entities.BaseEntity;
namespace Naava.Core.Entities
{
    public class VoluntaryAppointment : AuditableEntity
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Mobile { get; set; }
        public string HomePhone { get; set; }
        public int? Gender { get; set; }
        public string EmployerName { get; set; }
        public int BusinessAddressId { get; set; }
        public BusinessAddress BusinessAddress { get; set; }
        public int AppointmentSlotId { get; set; }
        public string? SubModule { get; set; }
        public virtual AppointmentSlots AppointmentSlots { get; set; }


    }
}
