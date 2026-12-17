namespace MedicalCenter.Repository;
using MedicalCenter.Domains;
using MedicalCenter.Types;
using Newtonsoft.Json;
public class MedicalRepository : IMedicalRepository
{
    private static List<Doctor> Doctors = new List<Doctor>();
    private static List<Patient> Patients = new List<Patient>();
    private static List<Appointment> Appointments = new List<Appointment>();

    public List<Doctor> GetDoctors() {
        return Doctors;
    }

    public List<Patient> GetPatients() {
        return Patients;
    }

    public List<Appointment> GetAppointments() {
        return Appointments;
    }

    public void LoadData()
    {
        using (StreamReader r = new StreamReader("data/doctors.json"))
        {
            string json = r.ReadToEnd();
            Doctors = JsonConvert.DeserializeObject<List<Doctor>>(json)!;
        }
        using (StreamReader r = new StreamReader("data/patients.json"))
        {
            string json = r.ReadToEnd();
            Patients = JsonConvert.DeserializeObject<List<Patient>>(json)!;
        }
        using (StreamReader r = new StreamReader("data/appointments.json"))
        {
            string json = r.ReadToEnd();
            Appointments = JsonConvert.DeserializeObject<List<Appointment>>(json)!;
        }
    }
}