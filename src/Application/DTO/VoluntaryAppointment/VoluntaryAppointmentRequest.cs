using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BusinessAddress;

namespace Naava.Application.DTO.VoluntaryAppointment
{
    public record VoluntaryAppointmentRequest : AuditableRequest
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
        public string SubModule { get; set; }
        public int AppointmentSlotId { get; set; }
        public BusinessAddressRequest BusinessAddress { get; set; }

    }
}
