namespace ClinicAPI.DTOs;

public class AppointmentResponseDto
{
    public int Id { get; set; }

    public string Doctor { get; set; } = string.Empty;

    public string Patient { get; set; } = string.Empty;

    public DateTime DateTime { get; set; }
}