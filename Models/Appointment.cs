namespace SanatoriumApp.Models;

public class Appointment
{
    public int Id { get; set; }
    public string PatientLogin { get; set; } = string.Empty;
    public int ProcedureId { get; set; }
    public string ProcedureTitle { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public string Status { get; set; } = "Подтверждена";
}