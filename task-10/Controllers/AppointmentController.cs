using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using system_management_doctor.Models;

namespace task_10.Controllers
{
    public class AppointmentController : Controller
    {
        private ApplicationDbContext _context = new ApplicationDbContext();

        public IActionResult Index(int id)
        {
            var doctor = _context.doctors.FirstOrDefault(d => d.DoctorID == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);

        }
        [HttpPost]
        public IActionResult Index(int DoctorID, string name, string phone, string message, DateTime date)
        {

            var doctor = _context.doctors.FirstOrDefault(d => d.DoctorID == DoctorID);
            if (doctor == null)
            {
                return BadRequest("Invalid DoctorID.");
            }

            var appointment = new Appointment
            {
                Name = name,
                phone = phone,
                message = message,
                DateTime = date,
                DoctorID = DoctorID
            };

            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }

            return View(doctor);

        }

        public IActionResult ListAppointments()
        {
            var appointments = _context.Appointments
                                .Include(a => a.doctor)
                                .ToList();
            return View(appointments);
        }

    }
}
