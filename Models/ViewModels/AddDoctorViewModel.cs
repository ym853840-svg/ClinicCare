using System.ComponentModel.DataAnnotations;

namespace ClinicCare.Models.ViewModels
{
    public class AddDoctorViewModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}