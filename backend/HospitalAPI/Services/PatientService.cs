using HospitalAPI.Models;
using MongoDB.Driver;

namespace HospitalAPI.Services
{
    public class PatientService
    {
        private readonly IMongoCollection<Patient> _patients;

        public PatientService(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var database = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);

            _patients = database.GetCollection<Patient>("Patients");
        }

        public List<Patient> Get() =>
            _patients.Find(patient => true).ToList();

        public Patient Create(Patient patient)
        {
            _patients.InsertOne(patient);
            return patient;
        }

        public void Update(string id, Patient patientIn) =>
            _patients.ReplaceOne(patient => patient.Id == id, patientIn);

        public void Delete(string id) =>
            _patients.DeleteOne(patient => patient.Id == id);
            public Patient GetByCredentials(string name, string password)
{
    return _patients
        .Find(p => p.Name == name && p.Password == password)
        .FirstOrDefault();
}
    }
}