namespace MedicalCenter.Presentation;
using MedicalCenter.Domains;
using MedicalCenter.DTO;
using MedicalCenter.Repository;
using MedicalCenter.Types;

public class Presentations
{
    public IMedicalRepository _repository;
    public Presentations(IMedicalRepository repository) {
        _repository = repository;
    }

    //1. Crie o relatório de todas as consultas
    public List<AppointmentDTO> ViewAppointments()
    {
        throw new NotImplementedException();
    }

    //2. Crie o relatório de consultas por status
    public List<AppointmentDetailedDTO> ViewScheduledAppointments(AppointmentStatus status)
    {
        throw new NotImplementedException();
    }
}