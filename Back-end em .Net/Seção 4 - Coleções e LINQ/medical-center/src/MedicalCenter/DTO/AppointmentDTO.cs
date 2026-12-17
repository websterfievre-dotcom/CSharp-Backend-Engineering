namespace MedicalCenter.DTO;

public class AppointmentDTO
{
    public int Id { get; set; }
    public DateTime Date{ get; set; }   
    public string? PatientName { get; set; }
    public string? DoctorName { get; set; }
    public string? Status { get; set; }
}

public class AppointmentDetailedDTO 
{
    public int Id { get; set; }
    public DateTime Date{ get; set; }   
    public string? PatientName { get; set; }
    public string? PatientBloodType { get; set;}
    public string? DoctorName { get; set; }
    public string? DoctorSpecialty { get; set;}
}