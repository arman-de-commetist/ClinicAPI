using ClinicAPI.Domain;

namespace ClinicAPI.Interfaces;

public interface IAppointmentRepository
{
    Task AddAsync(Appointment appointment);

    Task<bool> DoctorBusyAsync(int doctorId, DateTime dateTime);

    Task<bool> PatientBusyAsync(int patientId, DateTime dateTime);

    Task<List<Appointment>> GetPatientAppointmentsAsync(int patientId);
}