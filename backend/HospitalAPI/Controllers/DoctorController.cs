using Microsoft.AspNetCore.Mvc;
using HospitalAPI.Services;
using HospitalAPI.Models;

namespace HospitalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly DoctorService _doctorService;

        public DoctorController(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public ActionResult<List<Doctor>> Get()
        {
            return _doctorService.Get();
        }

        [HttpPost]
        public IActionResult Create(Doctor doctor)
        {
            _doctorService.Create(doctor);
            return Ok(doctor);
        }
        [HttpPut("{id}")]
public IActionResult Update(string id, Doctor doctor)
{
    _doctorService.Update(id, doctor);
    return NoContent();
}

[HttpDelete("{id}")]
public IActionResult Delete(string id)
{
    _doctorService.Delete(id);
    return NoContent();
}
    }
}