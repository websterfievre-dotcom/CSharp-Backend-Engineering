namespace MedicalCenter;
using MedicalCenter.Repository;
using MedicalCenter.Domains;
using MedicalCenter.Types;
using MedicalCenter.Presentation;
using MedicalCenter.DTO;
using ConsoleTables;

public class Program
{
    
    public static void Main(string[] args)
    {
        MedicalRepository _repository = new MedicalRepository();
        _repository.LoadData();
        Presentations _presentation = new Presentations(_repository);
        PrintMenu(_repository, _presentation);  
    }

    public static void PrintMenu(MedicalRepository _repository, Presentations _presentations)
    {
        Initial:
        Console.WriteLine("========================== Menu =========================");
        Console.WriteLine("=========================================================");
        Console.WriteLine("1 - Print all doctors");
        Console.WriteLine("2 - Print all patients");
        Console.WriteLine("3 - Print all appoinments");
        Console.WriteLine("4 - Print scheduled appoinments");
        Console.WriteLine("5 - Print completed appoinments");

        Console.WriteLine("Type your choice: ");
        string choice = Console.ReadLine()!;

        int choiceInt = 0; 
        bool success = Int32.TryParse(choice, out choiceInt);
        if (success)
        {
            switch (choiceInt) {
                case 1:
                    PrintAllDoctors(_repository);
                    break;
                case 2:
                    PrintAllPatients(_repository);
                    break;
                case 3:
                    List<AppointmentDTO> appointmentsReport = _presentations.ViewAppointments();
                    PrintReport(appointmentsReport);
                    break;
                case 4:
                    List<AppointmentDetailedDTO> scheduledAppointmentsReport = _presentations.ViewScheduledAppointments(AppointmentStatus.Scheduled);
                    PrintDetailedReport(scheduledAppointmentsReport);
                    break;
                case 5:
                    List<AppointmentDetailedDTO> completedAppointmentsReport = _presentations.ViewScheduledAppointments(AppointmentStatus.Completed);
                    PrintDetailedReport(completedAppointmentsReport);
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid choice");
        }
        goto Initial;
    }

    public static void PrintAllDoctors(MedicalRepository _repository)
    {
        Console.Clear();
        Console.WriteLine("======================== Doctors ========================");
        Console.WriteLine("=========================================================");
        var table = new ConsoleTable("Id", "Name", "Specialty");
        foreach(var doctor in _repository.GetDoctors())
        {
            table.AddRow(doctor.Id, doctor.Name, doctor.Specialty);
        }
        table.Write();
        Console.WriteLine("");
    }

    public static void PrintAllPatients(MedicalRepository _repository)
    {
        Console.Clear();
        Console.WriteLine("======================= Patients ========================");
        Console.WriteLine("=========================================================");

        var table = new ConsoleTable("Id", "Name", "Blood Type");
        foreach(var patient in _repository.GetPatients())
        {
            table.AddRow(patient.Id, patient.Name, patient.BloodType);
        }
        table.Write();
        Console.WriteLine("");
    }

    public static void PrintReport(List<AppointmentDTO> report) {
        Console.Clear();
        Console.WriteLine("======================= Report ==========================");
        Console.WriteLine("=========================================================");
        var table = new ConsoleTable("Id", "Date", "Patient", "Doctor", "Status");
        foreach(var item in report)
        {
            table.AddRow(item.Id, item.Date, item.PatientName, item.DoctorName, item.Status);
        }
        table.Write();

        Console.WriteLine("");
    }

    public static void PrintDetailedReport(List<AppointmentDetailedDTO> report) {
        Console.Clear();
        Console.WriteLine("================= Detailed Report =======================");
        Console.WriteLine("=========================================================");
        var table = new ConsoleTable("Id", "Date", "Patient", "Blood Type", "Doctor", "Specialty");
        foreach(var item in report)
        {
            table.AddRow(item.Id, item.Date, item.PatientName, item.PatientBloodType, item.DoctorName, item.DoctorSpecialty);
        }
        table.Write();

        Console.WriteLine("");
    }
}