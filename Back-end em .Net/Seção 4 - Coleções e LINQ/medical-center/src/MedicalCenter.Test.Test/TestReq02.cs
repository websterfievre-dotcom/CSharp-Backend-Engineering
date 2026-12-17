namespace MedicalCenter.Test.Test;
using Xunit;
using FluentAssertions;
using System.Collections.Generic;
using Moq;
using MedicalCenter;
using MedicalCenter.Domains;
using MedicalCenter.Repository;
using MedicalCenter.Presentation;
using System;
using MedicalCenter.Types;


public class TestReq02
{
    [Trait("Category", "2. Crie o relatório de consultas por status")]
    [Theory(DisplayName = "2. Crie o relatório de consultas por status")]
    [MemberData(nameof(MedicalTestData))]   

    public void TestViewAppointments(List<Doctor> mockListDoctors, List<Patient> mockListPatients, List<Appointment> mockListAppointments)
    {
        var mockRepository = new Mock<IMedicalRepository>();
        mockRepository.Setup(x => x.GetDoctors()).Returns(mockListDoctors);
        mockRepository.Setup(x => x.GetPatients()).Returns(mockListPatients);
        mockRepository.Setup(x => x.GetAppointments()).Returns(mockListAppointments);

        var presentation = new Presentations(mockRepository.Object);
        var result = presentation.ViewScheduledAppointments(AppointmentStatus.Completed);

        Assert.Equal(result[0].PatientName, mockListPatients[0].Name);
        Assert.Equal(result[0].DoctorName, mockListDoctors[0].Name);
        Assert.Equal(result[0].PatientBloodType, mockListPatients[0].BloodType);
        Assert.Equal(result[0].DoctorSpecialty, mockListDoctors[0].Specialty);

        Assert.Equal(result[1].PatientName, mockListPatients[1].Name);
        Assert.Equal(result[1].DoctorName, mockListDoctors[1].Name);
        Assert.Equal(result[1].PatientBloodType, mockListPatients[1].BloodType);
        Assert.Equal(result[1].DoctorSpecialty, mockListDoctors[1].Specialty);
    }


    public static TheoryData<List<Doctor>, List<Patient>, List<Appointment>> MedicalTestData => new TheoryData<List<Doctor>, List<Patient>, List<Appointment>>
    {
        {
            new List<Doctor> { 
                new Doctor { Id = 1, Name = "Juliana", Specialty = "Pediatrics" },
                new Doctor { Id = 2, Name = "Sophia", Specialty = "Dermatology" }
            },
            new List<Patient> {
                new Patient { Id = 1, Name = "Carla Gomez", BloodType = "A+"},
                new Patient { Id = 2, Name = "Ana Hernandez", BloodType = "O+"}
            },
            new List<Appointment> {
                new Appointment { Id = 1, Date = new DateTime(2024, 1,4), Patient = 1, Doctor = 2, Status = AppointmentStatus.Scheduled},
                new Appointment { Id = 2, Date = new DateTime(2024, 1,3), Patient = 2, Doctor = 1, Status = AppointmentStatus.Confirmed},
                new Appointment { Id = 3, Date = new DateTime(2024, 1,2), Patient = 1, Doctor = 1, Status = AppointmentStatus.Completed},
                new Appointment { Id = 4, Date = new DateTime(2024, 1,1), Patient = 2, Doctor = 2, Status = AppointmentStatus.Completed}
            }
        }
    };
}