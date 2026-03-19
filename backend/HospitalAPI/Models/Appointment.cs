using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalAPI.Models
{
    public class Appointment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("patientId")]
        public string? PatientId { get; set; }

        [BsonElement("doctorId")]
        public string? DoctorId { get; set; }

        [BsonElement("doctorName")]
        public string? DoctorName { get; set; }

        [BsonElement("appointmentDate")]
        public DateTime AppointmentDate { get; set; }

        [BsonElement("reason")]
        public string? Reason { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = "Scheduled";
    }
}