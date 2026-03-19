using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalAPI.Models
{
    public class Patient
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = null!;

        public string Password { get; set; } = null!;

        public int Age { get; set; }

        public string Gender { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Address { get; set; } = null!;
    }
}