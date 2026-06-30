namespace ClinicAPI.DTOs;

public class CreateAppointmentDto
{
    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    public DateTime DateTime { get; set; }
}