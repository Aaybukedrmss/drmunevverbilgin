using System.ComponentModel.DataAnnotations;

namespace DoctorPresentation.Models
{
    public class Education
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Institution { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Degree { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FieldOfStudy { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
