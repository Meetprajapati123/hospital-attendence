using HospitalAPI.Models;
using MongoDB.Driver;

namespace HospitalAPI.Services
{
    public class DoctorService
    {
        private readonly IMongoCollection<Doctor> _doctors;

        public DoctorService(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var database = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);

            _doctors = database.GetCollection<Doctor>("Doctors");
        }

        public List<Doctor> Get() =>
            _doctors.Find(doctor => true).ToList();

        public Doctor Create(Doctor doctor)
        {
            _doctors.InsertOne(doctor);
            return doctor;
        }
        public void Update(string id, Doctor doctorIn) =>
    _doctors.ReplaceOne(doctor => doctor.Id == id, doctorIn);

public void Delete(string id) =>
    _doctors.DeleteOne(doctor => doctor.Id == id);

    public Doctor GetById(string id) =>
            _doctors.Find(doctor => doctor.Id == id).FirstOrDefault();

        public Doctor? GetByCredentials(string email, string password)
        {
            return _doctors
                .Find(d => d.Email == email && d.Password == password)
                .FirstOrDefault();
        }
    }
}