namespace ServiceTicketing.EfDemo.Models;

public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; }

    // Navigation: one Tag can participate in many TicketTag join rows
    public ICollection<TicketTag> TicketTags { get; set; }
}