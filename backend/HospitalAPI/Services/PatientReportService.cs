using HospitalAPI.Models;
using MongoDB.Driver;

namespace HospitalAPI.Services
{
    public class PatientReportService
    {
        private readonly IMongoCollection<PatientReport> _reports;

        public PatientReportService(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var database = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);

            _reports = database.GetCollection<PatientReport>("PatientReports");
        }

        public PatientReport Create(PatientReport report)
        {
            _reports.InsertOne(report);
            return report;
        }

        public List<PatientReport> GetByPatientAndDoctor(string patientId, string doctorId) =>
            _reports.Find(r => r.PatientId == patientId && r.DoctorId == doctorId).ToList();

        public List<PatientReport> GetByPatient(string patientId) =>
            _reports.Find(r => r.PatientId == patientId).ToList();

        public PatientReport? GetById(string id) =>
            _reports.Find(r => r.Id == id).FirstOrDefault();
    }
}

