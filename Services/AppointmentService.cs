using ClinicAPI.Domain;
using ClinicAPI.DTOs;
using ClinicAPI.Interfaces;

namespace ClinicAPI.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        if (await _repository.DoctorBusyAsync(dto.DoctorId, dto.DateTime))
        {
            throw new BadHttpRequestException("Это время у врача уже занято");
        }

        if (await _repository.PatientBusyAsync(dto.PatientId, dto.DateTime))
        {
            throw new BadHttpRequestException("Вы уже записаны к другому специалисту на это время");
        }

        var appointment = new Appointment
        {
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            DateTime = DateTime.SpecifyKind(dto.DateTime, DateTimeKind.Utc)
        };

        await _repository.AddAsync(appointment);
    }

    public async Task<List<AppointmentResponseDto>> GetAppointmentsByPatientAsync(int patientId)
    {
        var appointments = await _repository.GetPatientAppointmentsAsync(patientId);

        return appointments.Select(a => new AppointmentResponseDto
        {
            Id = a.Id,
            Doctor = a.Doctor.FullName,
            Patient = a.Patient?.FullName ?? "",
            DateTime = a.DateTime
        }).ToList();
    }
}