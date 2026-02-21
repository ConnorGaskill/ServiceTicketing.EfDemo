namespace ServiceTicketing.EfDemo.Models;

public class Ticket
{
    public int TicketId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // We are using simple strings for Week 6.
    // Enums and relationships can be introduced later if desired.
    public string Status { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string? ResolutionSummary { get; set; }

    public DateTime CreatedOn { get; set; }
}