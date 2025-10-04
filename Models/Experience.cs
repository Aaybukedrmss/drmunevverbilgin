using System.ComponentModel.DataAnnotations;

namespace DoctorPresentation.Models
{
    public class Experience
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Institution { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Position { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsCurrentPosition { get; set; } = false;

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
