namespace ClinicCare.Models.ViewModels
{
    /// <summary>
    /// ViewModel dedicated to displaying a summary of appointments in a table.
    /// </summary>
    public class AppointmentListViewModel
    {
        public int AppointmentId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string DoctorName { get; set; } = string.Empty;

        public string AppointmentDate { get; set; } = string.Empty;

        public string AppointmentTime { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}