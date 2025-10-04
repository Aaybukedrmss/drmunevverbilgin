using System.ComponentModel.DataAnnotations;

namespace DoctorPresentation.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(200)]
        public string? HeadOfDepartment { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        public List<Doctor> Doctors { get; set; } = new();
    }
}
