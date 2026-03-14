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

    public int UserId { get; set; }
    public User User { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }

    // Navigation: one Ticket can participate in many TicketTag join rows
    public ICollection<TicketTag> TicketTags { get; set; }
}