namespace SanatoriumApp.Models;

public class Procedure
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public int DurationMin { get; set; }
}
