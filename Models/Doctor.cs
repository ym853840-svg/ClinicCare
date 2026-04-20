using System.ComponentModel.DataAnnotations;

namespace ClinicCare.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        // Will be linked to the Identity User table later
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        // Navigation Properties
        public ICollection<DoctorAvailability> Availabilities { get; set; } = new List<DoctorAvailability>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
