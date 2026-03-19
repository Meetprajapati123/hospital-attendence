using Microsoft.AspNetCore.Mvc;
using HospitalAPI.Services;

namespace HospitalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly PatientService _patientService;
        private readonly DoctorService _doctorService;

        public AuthController(PatientService patientService, DoctorService doctorService)
        {
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginModel model)
        {
            if(model.Username == "admin" && model.Password == "admin123")
            {
                return Ok(new {
                    token = "demo-jwt-token",
                    role = "Admin"
                });
            }

            // Try doctor login (using Email as username)
            var doctor = _doctorService.GetByCredentials(model.Username, model.Password);

            if (doctor != null)
            {
                return Ok(new
                {
                    token = "demo-jwt-token",
                    role = "Doctor",
                    doctorId = doctor.Id,
                    name = doctor.Name,
                    specialization = doctor.Specialization,
                    phone = doctor.Phone,
                    email = doctor.Email
                });
            }

            var patient = _patientService.GetByCredentials(model.Username, model.Password);

            if(patient != null)
            {
                return Ok(new {
                    token = "demo-jwt-token",
                    role = "Patient",
                    patientId = patient.Id,
                    name = patient.Name
                });
            }

            return Unauthorized();
        }
    }

    public class LoginModel
    {
        public string Username {get;set;}
        public string Password {get;set;}
    }
}