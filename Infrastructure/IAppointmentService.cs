using ClinicAPI.DTOs;

namespace ClinicAPI.Interfaces;

public interface IAppointmentService
{
    Task CreateAppointmentAsync(CreateAppointmentDto dto);

    Task<List<AppointmentResponseDto>> GetAppointmentsByPatientAsync(int patientId);
}