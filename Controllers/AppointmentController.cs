using ClinicCare.DAL;
using ClinicCare.Models;
using ClinicCare.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicCare.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly ClinicCareDbContext _context;

        public AppointmentController(ClinicCareDbContext context)
        {
            _context = context;
        }
        // 0. List All Appointments (GET)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Step 1: Database Execution
            // Fetch raw data and sort it using SQL-compatible types (DateTime and TimeSpan)
            var rawData = await _context.Appointments
                .AsNoTracking()
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .Select(a => new
                {
                    a.AppointmentId,
                    PatientName = a.Patient.FullName,
                    DoctorName = a.Doctor.FullName,
                    a.AppointmentDate, // Keep as DateTime
                    a.AppointmentTime, // Keep as TimeSpan
                    a.Status
                })
                .ToListAsync(); // <-- Query is executed on SQL Server here

            // Step 2: In-Memory Evaluation
            // Now that data is in RAM, we can use C# specific methods like .ToString("format")
            var appointments = rawData.Select(a => new AppointmentListViewModel
            {
                AppointmentId = a.AppointmentId,
                PatientName = a.PatientName,
                DoctorName = a.DoctorName,
                AppointmentDate = a.AppointmentDate.ToString("dd MMM yyyy"),
                AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                Status = a.Status
            }).ToList();

            return View(appointments);
        }

        // 3. Update Appointment Status (POST)

        [HttpPost]
        [ValidateAntiForgeryToken] // Security Best Practice
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            // 1. Find the appointment in the database
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            // 2. Update the status
            appointment.Status = newStatus;

            // 3. Save changes to the database
            await _context.SaveChangesAsync();

            // 4. Redirect back to the Dashboard to see the updated status
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Performance Optimization: Use AsNoTracking and Select only necessary columns
            var viewModel = new CreateAppointmentViewModel
            {
                Patients = await _context.Patients
                    .AsNoTracking()
                    .Select(p => new SelectListItem { Value = p.PatientId.ToString(), Text = p.FullName })
                    .ToListAsync(),

                Doctors = await _context.Doctors
                    .AsNoTracking()
                    .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.FullName })
                    .ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Security Best Practice: Prevents CSRF attacks
        public async Task<IActionResult> Create(CreateAppointmentViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Accuracy Check: Ensure the chosen date is not in the past
                if (model.AppointmentDate.Date < DateTime.Today)
                {
                    ModelState.AddModelError("AppointmentDate", "Cannot book an appointment in the past.");
                    await RepopulateLists(model);
                    return View(model);
                }

                var appointment = new Appointment
                {
                    PatientId = model.PatientId,
                    DoctorId = model.DoctorId,
                    AppointmentDate = model.AppointmentDate,
                    AppointmentTime = model.AppointmentTime,
                    Status = "Pending",
                    Notes = model.Notes
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            await RepopulateLists(model);
            return View(model);
        }

        // Helper method to keep code DRY (Don't Repeat Yourself)
        private async Task RepopulateLists(CreateAppointmentViewModel model)
        {
            model.Patients = await _context.Patients
                .AsNoTracking()
                .Select(p => new SelectListItem { Value = p.PatientId.ToString(), Text = p.FullName })
                .ToListAsync();

            model.Doctors = await _context.Doctors
                .AsNoTracking()
                .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.FullName })
                .ToListAsync();
        }
    }
}