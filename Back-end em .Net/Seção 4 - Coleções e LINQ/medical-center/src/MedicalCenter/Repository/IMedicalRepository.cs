namespace MedicalCenter.Repository;
using MedicalCenter.Domains;

public interface IMedicalRepository 
{
    List<Doctor> GetDoctors();
    List<Patient> GetPatients();
    List<Appointment> GetAppointments();
    void LoadData();
}