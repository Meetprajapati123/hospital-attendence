using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalAPI.Models
{
    public class Doctor
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = null!;

        public string Specialization { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Email { get; set; } = null!;

        // Simple password field for demo login
        public string Password { get; set; } = "doctor123";
    }
}