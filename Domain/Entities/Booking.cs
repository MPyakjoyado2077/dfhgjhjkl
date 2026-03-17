namespace Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WorkspaceId { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
