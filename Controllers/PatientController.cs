using ClinicCare.DAL;
using ClinicCare.Models;
using ClinicCare.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ClinicCare.Controllers
{
    // [Authorize] ensures only logged-in staff/doctors can add patients
    [Authorize]
    public class PatientController : Controller
    {
        private readonly ClinicCareDbContext _context;

        public PatientController(ClinicCareDbContext context)
        {
            _context = context;
        }

        // 1. Add Patient (GET)
        [HttpGet]
        public IActionResult AddPatient()
        {
            return View();
        }

        // 2. Add Patient (POST)
        [HttpPost]
        public async Task<IActionResult> AddPatient(AddPatientViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Map ViewModel to the Domain Model
                var patient = new Patient
                {
                    FullName = model.FullName,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    Phone = model.Phone,
                    Address = model.Address,
                    CreatedAt = DateTime.UtcNow // Best practice: Save time in UTC
                };

                // Add and save asynchronously
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                // Redirect to a list of patients or home (we'll create the list later)
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
    }
}