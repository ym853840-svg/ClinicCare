using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicCare.Models
{
    public class DoctorAvailability
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DoctorId { get; set; } // Foreign Key

        [Required]
        public DayOfWeek DayOfWeek { get; set; } // Built-in C# enum for days of the week

        [Required]
        public TimeSpan StartTime { get; set; } // TimeSpan is optimal for storing time without dates

        [Required]
        public TimeSpan EndTime { get; set; }

        // Navigation Property
        [ForeignKey("DoctorId")]
        public Doctor Doctor { get; set; } = null!;

    }
}
