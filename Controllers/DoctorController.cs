using ClinicCare.DAL;
using ClinicCare.Models;
using ClinicCare.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClinicCare.Controllers
{
    // [Authorize] means no one can access this controller unless they are logged in.
    [Authorize]
    public class DoctorController : Controller
    {
        private readonly ClinicCareDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        // Dependency Injection for Database and User Management
        public DoctorController(ClinicCareDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. Add Doctor (GET) - Opens the page

        [HttpGet]
        public IActionResult AddDoctor()
        {
            return View();
        }

        // 2. Add Doctor (POST) - Saves to Database

        [HttpPost]
        public async Task<IActionResult> AddDoctor(AddDoctorViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Professional Trick: Get the unique ID of the currently logged-in user
                var userId = _userManager.GetUserId(User);

                // Guard: ensure userId is not null before assigning to non-nullable property
                if (userId == null)
                {
                    // Should not happen because controller is protected by [Authorize],
                    // but guard for static analysis and unexpected states.
                    return Forbid();
                }

                // Check if this user already created a doctor profile to prevent duplicates
                var existingDoctor = _context.Doctors.FirstOrDefault(d => d.UserId == userId);
                if (existingDoctor != null)
                {
                    ModelState.AddModelError(string.Empty, "You already have a doctor profile.");
                    return View(model);
                }

                // Map the ViewModel to the actual Domain Model
                var doctor = new Doctor
                {
                    UserId = userId, // Linking the User Account to the Doctor Profile
                    FullName = model.FullName,
                    Specialization = model.Specialization,
                    Phone = model.Phone
                };

                // Save to Database asynchronously for high performance
                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();

                // Redirect to Home after success (We will change this to Doctor Dashboard later)
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
        // ==========================================
        // 3. Add Availability (GET) 
        // ==========================================
        [HttpGet]
        public IActionResult AddAvailability()
        {
            // Security Check: Make sure the logged-in user actually has a Doctor profile first
            var userId = _userManager.GetUserId(User);
            var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                // If they are not a doctor yet, force them to complete their profile
                return RedirectToAction("AddDoctor");
            }

            return View();
        }

        // ==========================================
        // 4. Add Availability (POST)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddAvailability(AddAvailabilityViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Get the current user
                var userId = _userManager.GetUserId(User);

                // 2. Find the Doctor record linked to this user
                var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == userId);

                if (doctor == null)
                {
                    return RedirectToAction("AddDoctor");
                }

                // 3. Logic Check: Ensure Start Time is before End Time
                if (model.StartTime >= model.EndTime)
                {
                    ModelState.AddModelError(string.Empty, "End time must be after start time.");
                    return View(model);
                }

                // 4. Map and Save to Database
                var availability = new DoctorAvailability
                {
                    DoctorId = doctor.DoctorId, // Link to the correct doctor
                    DayOfWeek = model.DayOfWeek,
                    StartTime = model.StartTime,
                    EndTime = model.EndTime
                };

                _context.DoctorAvailabilities.Add(availability);
                await _context.SaveChangesAsync();

                // Redirect to a success page or back to home (can be changed to a Doctor Dashboard later)
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
    }
}