namespace ClinicAPI.Domain;

public class Doctor
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public int SpecialtyId { get; set; }

    public Specialty Specialty { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}