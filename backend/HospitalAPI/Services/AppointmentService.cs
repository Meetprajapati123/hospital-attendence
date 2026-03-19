using HospitalAPI.Models;
using MongoDB.Driver;

namespace HospitalAPI.Services
{
    public class AppointmentService
    {
        private readonly IMongoCollection<Appointment> _appointments;

        public AppointmentService(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var database = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);

            _appointments = database.GetCollection<Appointment>("Appointments");
        }

        // Get all appointments
        public List<Appointment> Get() =>
            _appointments.Find(a => true).ToList();

        // Get appointments by patient
        public List<Appointment> GetByPatientId(string patientId) =>
            _appointments.Find(a => a.PatientId == patientId).ToList();

        // Get appointments by doctor (by id only)
        public List<Appointment> GetByDoctorId(string doctorId) =>
            _appointments.Find(a => a.DoctorId == doctorId).ToList();

        // Get appointments by doctor, with optional name fallback
        // This helps if some existing records were created with only DoctorName filled.
        public List<Appointment> GetByDoctor(string doctorId, string? doctorName)
        {
            var filter = Builders<Appointment>.Filter.Eq(a => a.DoctorId, doctorId);

            if (!string.IsNullOrWhiteSpace(doctorName))
            {
                var nameFilter = Builders<Appointment>.Filter.Eq(a => a.DoctorName, doctorName);
                filter = Builders<Appointment>.Filter.Or(filter, nameFilter);
            }

            return _appointments.Find(filter).ToList();
        }

        // Create appointment
        public Appointment Create(Appointment appointment)
        {
            _appointments.InsertOne(appointment);
            return appointment;
        }

        // Update status (Admin Accept / Cancel)
        public void UpdateStatus(string id, string status)
        {
            var update = Builders<Appointment>.Update.Set(a => a.Status, status);

            _appointments.UpdateOne(a => a.Id == id, update);
        }

        // Reschedule appointment (update date and optionally reason)
        public void Reschedule(string id, DateTime newDate, string? newReason = null)
        {
            var update = Builders<Appointment>.Update
                .Set(a => a.AppointmentDate, newDate);

            if (!string.IsNullOrWhiteSpace(newReason))
            {
                update = update.Set(a => a.Reason, newReason);
            }

            _appointments.UpdateOne(a => a.Id == id, update);
        }

        // Delete appointment
        public void Delete(string id) =>
            _appointments.DeleteOne(a => a.Id == id);
    }
}