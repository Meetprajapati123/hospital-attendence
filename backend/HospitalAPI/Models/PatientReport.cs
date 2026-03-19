using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalAPI.Models
{
    public class PatientReport
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("patientId")]
        public string? PatientId { get; set; }

        [BsonElement("doctorId")]
        public string? DoctorId { get; set; }

        [BsonElement("appointmentId")]
        public string? AppointmentId { get; set; }

        [BsonElement("fileName")]
        public string FileName { get; set; } = string.Empty;

        [BsonElement("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [BsonElement("uploadedAt")]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}

