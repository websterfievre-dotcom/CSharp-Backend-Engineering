namespace MedicalCenter.Domains;
using MedicalCenter.Types;

public class Appointment
{
    public int Id { get; set; }
    public DateTime Date{ get; set; }   
    public int Patient { get; set; }
    public int Doctor { get; set; }
    public AppointmentStatus Status { get; set; }
}