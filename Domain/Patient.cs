namespace ClinicAPI.Domain;

public class Patient
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}