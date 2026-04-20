using System.ComponentModel.DataAnnotations;

namespace ClinicCare.Models
{
    public class Patient
    {
        [Key] // Defines the Primary Key
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Phone] // Validates that the input is a valid phone number format
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // Automatically records the creation time in UTC
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property: Links the patient to their appointments
        // Performance tip: Initialize with an empty list to avoid NullReferenceException
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    
    }
}
