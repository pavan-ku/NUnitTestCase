using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.MedicalDetails
{
    public record MedicalDetailsRequest : AuditableRequest
    {
        public Guid userId { get; set; }
        public double hieght { get; set; }
        public double weight { get; set; }
        public double BMI { get; set; }
        public List<Allergies> allergies { get; set; }
        public bool DM { get; set; }
        public bool HT { get; set; }
        public bool OSA { get; set; }
        public bool HC { get; set; }
        public bool athrities { get; set; }
        public bool CAD { get; set; }
        public bool GERD { get; set; }
        public bool pouchDilation { get; set; }
        public bool fattyLiver { get; set; }
    }
    public record Allergies
    {
        public string Name { get; set; }
    }
}
