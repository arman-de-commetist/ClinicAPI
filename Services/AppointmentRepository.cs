using ClinicAPI.Domain;
using ClinicAPI.Infrastructure;
using ClinicAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DoctorBusyAsync(int doctorId, DateTime dateTime)
    {
        dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

        return await _context.Appointments
            .AnyAsync(a => a.DoctorId == doctorId && a.DateTime == dateTime);
    }

    public async Task<bool> PatientBusyAsync(int patientId, DateTime dateTime)
    {
        dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

        return await _context.Appointments
            .AnyAsync(a => a.PatientId == patientId && a.DateTime == dateTime);
    }

    public async Task<List<Appointment>> GetPatientAppointmentsAsync(int patientId)
    {
        return await _context.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Where(a => a.PatientId == patientId)
            .ToListAsync();
    }
}