using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicCare.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new appointment.
    /// Optimized for high performance by carrying only necessary UI data.
    /// </summary>
    public class CreateAppointmentViewModel
    {
        [Required(ErrorMessage = "Please select a patient.")]
        [Display(Name = "Patient Name")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Please select a doctor.")]
        [Display(Name = "Doctor Name")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "The appointment date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        // Custom logic can be added here to prevent booking in the past
        public DateTime AppointmentDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "The appointment time is required.")]
        [DataType(DataType.Time)]
        [Display(Name = "Appointment Time")]
        public TimeSpan AppointmentTime { get; set; }

        [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        // Collections for dropdowns - using IEnumerable for better memory performance
        public IEnumerable<SelectListItem>? Patients { get; set; }
        public IEnumerable<SelectListItem>? Doctors { get; set; }
    }
}