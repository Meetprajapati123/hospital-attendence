using HospitalAPI.Models;
using HospitalAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientReportController : ControllerBase
    {
        private readonly PatientReportService _reportService;
        private readonly IWebHostEnvironment _env;

        public PatientReportController(PatientReportService reportService, IWebHostEnvironment env)
        {
            _reportService = reportService;
            _env = env;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(20 * 1024 * 1024)] // 20 MB
        public async Task<IActionResult> Upload(
            [FromForm] IFormFile file,
            [FromForm] string patientId,
            [FromForm] string doctorId,
            [FromForm] string? appointmentId = null)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var uploadsRoot = Path.Combine(_env.ContentRootPath, "Reports");
            if (!Directory.Exists(uploadsRoot))
            {
                Directory.CreateDirectory(uploadsRoot);
            }

            var safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var fullPath = Path.Combine(uploadsRoot, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var report = new PatientReport
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentId = appointmentId,
                FileName = file.FileName,
                FilePath = safeFileName,
                UploadedAt = DateTime.UtcNow
            };

            _reportService.Create(report);

            return Ok(report);
        }

        [HttpGet("patient/{patientId}/doctor/{doctorId}")]
        public ActionResult<List<PatientReport>> GetByPatientAndDoctor(string patientId, string doctorId)
        {
            return _reportService.GetByPatientAndDoctor(patientId, doctorId);
        }

        [HttpGet("file/{id}")]
        public IActionResult Download(string id)
        {
            var report = _reportService.GetById(id);

            if (report == null)
            {
                return NotFound();
            }

            var uploadsRoot = Path.Combine(_env.ContentRootPath, "Reports");
            var fullPath = Path.Combine(uploadsRoot, report.FilePath);

            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound();
            }

            var contentType = "application/pdf";
            return PhysicalFile(fullPath, contentType, report.FileName);
        }
    }
}

