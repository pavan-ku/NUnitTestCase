using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class MedicalDetails : AuditableEntity
    {
        public Guid UserId { get; set; }
        public double Hieght { get; set; }
        public double Weight { get; set; }
        public double BMI { get; set; }
        public string? Allergies { get; set; }
        public bool DM { get; set; }
        public bool HT { get; set; }
        public bool OSA { get; set; }
        public bool HC { get; set; }
        public bool Athrities { get; set; }
        public bool CAD { get; set; }
        public bool GERD { get; set; }
        public bool PouchDilation { get; set; }
        public bool FattyLiver { get; set; }
    }
}
