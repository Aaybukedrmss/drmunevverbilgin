using System.ComponentModel.DataAnnotations;

namespace DoctorPresentation.Models
{
    public class Specialization
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public List<DoctorSpecialization> DoctorSpecializations { get; set; } = new();
    }

    public class DoctorSpecialization
    {
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int SpecializationId { get; set; }
        public Specialization? Specialization { get; set; }
    }
}
