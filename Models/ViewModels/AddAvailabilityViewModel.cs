using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicCare.Models.ViewModels
{
    public class AddAvailabilityViewModel
    {
        [Required(ErrorMessage = "Please select a day of the week")]
        public DayOfWeek DayOfWeek { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }
    }
}