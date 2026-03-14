namespace ServiceTicketing.EfDemo.Models;

public class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }

    public string? PhoneNumber { get; set; }

    public ICollection<Ticket> Tickets { get; set; }
}