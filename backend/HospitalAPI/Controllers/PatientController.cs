using Microsoft.AspNetCore.Mvc;
using HospitalAPI.Services;
using HospitalAPI.Models;

namespace HospitalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientController(PatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public ActionResult<List<Patient>> Get()
        {
            return _patientService.Get();
        }

        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            _patientService.Create(patient);
            return Ok(patient);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, Patient patient)
        {
            _patientService.Update(id, patient);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            _patientService.Delete(id);
            return NoContent();
        }
    }
}