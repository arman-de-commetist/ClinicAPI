namespace ClinicAPI.DTOs;

public class CreateDoctorDto
{
    public string FullName { get; set; } = string.Empty;

    public int SpecialtyId { get; set; }
}