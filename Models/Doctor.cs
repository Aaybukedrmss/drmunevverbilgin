using System.ComponentModel.DataAnnotations;

namespace DoctorPresentation.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ProfileImage { get; set; }

        [StringLength(1000)]
        public string? Biography { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(50)]
        public string? Gender { get; set; }

        [StringLength(100)]
        public string? Title { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public List<Education> Educations { get; set; } = new();
        public List<Experience> Experiences { get; set; } = new();
        public List<DoctorSpecialization> DoctorSpecializations { get; set; } = new();

        // Computed properties
        public string FullName => $"{FirstName} {LastName}";
    }
}
