namespace DigitalBalance.Models;

public sealed class AlternativeActivity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StartHour { get; set; }
    public int EndHour { get; set; }
    public string Category { get; set; } = string.Empty;
}
