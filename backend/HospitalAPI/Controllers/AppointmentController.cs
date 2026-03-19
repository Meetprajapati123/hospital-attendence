using Microsoft.AspNetCore.Mvc;
using HospitalAPI.Services;
using HospitalAPI.Models;

namespace HospitalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;
        private readonly DoctorService _doctorService;

        public AppointmentController(
            AppointmentService appointmentService,
            DoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
        }

        // Get all appointments (Admin)
        [HttpGet]
        public ActionResult<List<Appointment>> Get()
        {
            return _appointmentService.Get();
        }

        // Get appointments by patient
        [HttpGet("patient/{patientId}")]
        public ActionResult<List<Appointment>> GetByPatient(string patientId)
        {
            return _appointmentService.GetByPatientId(patientId);
        }

        // Get appointments by doctor
        [HttpGet("doctor/{doctorId}")]
        public ActionResult<List<Appointment>> GetByDoctor(string doctorId)
        {
            // Primary match by doctorId, but also fall back to DoctorName
            // so older appointments that were stored with only the name
            // (e.g. "dr dhruvil") are still visible to that doctor.

            string? doctorName = null;

            var doctor = _doctorService.GetById(doctorId);
            if (doctor != null)
            {
                doctorName = doctor.Name;
            }

            return _appointmentService.GetByDoctor(doctorId, doctorName);
        }

        // Create appointment
        [HttpPost]
        public IActionResult CreateAppointment(Appointment appointment)
        {
            // Default to Pending if not explicitly provided
            if (string.IsNullOrWhiteSpace(appointment.Status))
            {
                appointment.Status = "Pending";
            }

            var doctor = _doctorService.GetById(appointment.DoctorId);

            if (doctor != null)
            {
                appointment.DoctorName = doctor.Name;
            }

            _appointmentService.Create(appointment);

            return Ok(appointment);
        }

        // Update appointment status
        [HttpPut("status/{id}")]
        public IActionResult UpdateStatus(string id, string status)
        {
            _appointmentService.UpdateStatus(id, status);
            return Ok();
        }

        // Reschedule appointment (update date and optional reason)
        [HttpPut("reschedule/{id}")]
        public IActionResult Reschedule(string id, [FromBody] RescheduleRequest request)
        {
            _appointmentService.Reschedule(id, request.NewDate, request.NewReason);
            return Ok();
        }

        // Delete appointment
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            _appointmentService.Delete(id);
            return NoContent();
        }

        public class RescheduleRequest
        {
            public DateTime NewDate { get; set; }
            public string? NewReason { get; set; }
        }
    }
}