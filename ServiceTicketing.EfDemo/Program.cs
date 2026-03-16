using Microsoft.EntityFrameworkCore;
using ServiceTicketing.EfDemo.Data;
using ServiceTicketing.EfDemo.Models;
using ServiceTicketing.EfDemo.Repositories;

Console.WriteLine("Starting Week 9 EF Core...");
Console.WriteLine("------------------------------------------------------");

using var db = new ServiceTicketingContext();

//The AI hallucinated the existence of the repository layer and it needed to be built from scratch.
//This means that extra effort was put into this assignment than otherwise necessary.

var repo = new TicketRepository(db);

Week9Part3(repo);

static void Week9Part1(TicketRepository repo)
{
    List<Ticket> tickets = repo.GetTicketsByStatus("Open");

    var testTicket = tickets.FirstOrDefault();

    Console.WriteLine("Accessing open tickets");

    foreach (Ticket t in tickets)
    {
        Console.WriteLine($"ID: {t.TicketId}, Status {t.Status}");
    }

    Console.WriteLine($"Changing ticket with ID: {testTicket.TicketId} to \"Closed\"");
    testTicket.Status = "Closed";

    repo.UpdateTicket(testTicket);

    testTicket = repo.GetTicketById(testTicket.TicketId);
    Console.WriteLine($"Ticket {testTicket.TicketId} changed to {testTicket.Status}");

}

static void Week9Part3(TicketRepository repo)
{
    List<Ticket> tickets = repo.GetTicketsByStatus("Open");

    var testTicket = tickets.FirstOrDefault();

    Console.WriteLine($"Updating ticket status with ID {testTicket.TicketId} to \"Closed\"");

    Console.WriteLine($"\nBefore operation: ID = {testTicket.TicketId}, Status = \"{testTicket.Status}\"");

    repo.CloseTicket(testTicket);

    repo.GetTicketById(testTicket.TicketId);

    Console.WriteLine($"\nAfter operation: ID = {testTicket.TicketId}, Status = \"{testTicket.Status}\"");

}
static void Week9Part2(ServiceTicketingContext context)

{
    Console.WriteLine("NO TRACKING QUERY\n");

    var ticket = context.Tickets
        .AsNoTracking()
        .First();

    Console.WriteLine($"Original status: {ticket.Status}");

    ticket.Status = "NoTrackingChange";

    context.SaveChanges();

    Console.WriteLine("SaveChanges called, but nothing updated.\n");
}
static void EagerLoadingTest(ServiceTicketingContext db)
{
    Console.WriteLine("Eager Loading Test");

    var tickets = db.Tickets.OrderByDescending(t => t.TicketId)
        .Include(t => t.User)
        .Take(5).ToList();

    Console.WriteLine($"Tickets loaded: {tickets.Count()}");

    var first = tickets.FirstOrDefault();
    if (first == null) return;

    Console.WriteLine($"TicketId={first.TicketId}");
    Console.WriteLine($"User loaded? {(first.User != null ? "Yes" : "No")}");
    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}

static void ExplicitLoadingTest(ServiceTicketingContext db)
{
    Console.WriteLine("Explicit loading test");

    var tickets = db.Tickets.OrderByDescending(t => t.TicketId)
        .Take(5).ToList();

    Console.WriteLine("Explicit loading starts here");

    foreach (var ticket in tickets)
    {
        db.Entry(ticket).Reference(t => t.User).Load();
    }

    Console.WriteLine($"User loaded after explicit load? {(tickets.FirstOrDefault().User != null ? "Yes" : "No")}");
}


// ---------------------------
// Step 14: Baseline - no Include
// ---------------------------
static void Step14_Baseline_NoInclude(ServiceTicketingContext db)
{
    Console.WriteLine("Step 14: Baseline query WITHOUT Include()");
    Console.WriteLine("Expected: Tickets load, but navigation properties are not populated.");
    Console.WriteLine();

    var tickets = db.Tickets
        .OrderByDescending(t => t.TicketId)
        .Take(3)
        .ToList();

    Console.WriteLine($"Tickets loaded: {tickets.Count}");

    var first = tickets.FirstOrDefault();
    if (first == null)
    {
        Console.WriteLine("No tickets found. Insert at least one Ticket before continuing.");
        return;
    }

    Console.WriteLine($"Sample TicketId={first.TicketId}");
    Console.WriteLine($"User loaded? {(first.User != null ? "Yes" : "No (expected)")}");
    Console.WriteLine($"Category loaded? {(first.Category != null ? "Yes" : "No (expected)")}");
    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}


// ---------------------------
// Step 15: Eager loading - Include
// ---------------------------
static void Step15_EagerLoading_UserAndCategory(ServiceTicketingContext db)
{
    Console.WriteLine("Step 15: Eager loading with Include(User) and Include(Category)");
    Console.WriteLine("Expected: One query loads Tickets + related User + related Category.");
    Console.WriteLine();

    var tickets = db.Tickets
        .Include(t => t.User)
        .Include(t => t.Category)
        .OrderByDescending(t => t.TicketId)
        .Take(3)
        .ToList();

    var first = tickets.FirstOrDefault();
    if (first == null) return;

    Console.WriteLine($"TicketId={first.TicketId}");
    Console.WriteLine($"User loaded? {(first.User != null ? "Yes" : "No")}");
    Console.WriteLine($"Category loaded? {(first.Category != null ? "Yes" : "No")}");
    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}


// ---------------------------
// Step 16: Explicit loading - Entry().Reference().Load()
// ---------------------------
static void Step16_ExplicitLoading_UserAndCategory(ServiceTicketingContext db)
{
    Console.WriteLine("Step 16: Explicit loading with Entry().Reference().Load()");
    Console.WriteLine("Expected: Ticket loads first, then separate queries load User and Category.");
    Console.WriteLine();

    var ticket = db.Tickets
        .OrderByDescending(t => t.TicketId)
        .FirstOrDefault();

    if (ticket == null) return;

    Console.WriteLine($"Loaded TicketId={ticket.TicketId} (no Include).");
    Console.WriteLine($"User loaded initially? {(ticket.User != null ? "Yes" : "No (expected)")}");

    db.Entry(ticket).Reference(t => t.User).Load();
    db.Entry(ticket).Reference(t => t.Category).Load();

    Console.WriteLine($"User loaded after explicit load? {(ticket.User != null ? "Yes" : "No")}");
    Console.WriteLine($"Category loaded after explicit load? {(ticket.Category != null ? "Yes" : "No")}");
    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}


// ---------------------------
// Step 17: Eager loading tags via explicit join entity
// ---------------------------
static void Step17_EagerLoading_Tags_JoinEntity(ServiceTicketingContext db)
{
    Console.WriteLine("Step 17: Eager loading Tags via TicketTags (Include + ThenInclude)");
    Console.WriteLine("Expected: Ticket loads with TicketTags, and each TicketTag loads its Tag.");
    Console.WriteLine();

    var ticket = db.Tickets
        .Include(t => t.TicketTags)
            .ThenInclude(tt => tt.Tag)
        .OrderByDescending(t => t.TicketId)
        .FirstOrDefault();

    if (ticket == null) return;

    Console.WriteLine($"TicketId={ticket.TicketId}");
    Console.WriteLine($"TicketTags loaded: {ticket.TicketTags.Count}");

    foreach (var tt in ticket.TicketTags)
    {
        Console.WriteLine($" - Tag: {tt.Tag?.Name}");
    }

    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}


// ---------------------------
// Step 18: Explicit loading tags via join entity
// ---------------------------
static void Step18_ExplicitLoading_Tags_JoinEntity(ServiceTicketingContext db)
{
    Console.WriteLine("Step 18: Explicit loading Tags via join entity");
    Console.WriteLine("Expected: Ticket loads first, then TicketTags are loaded, then Tags load one-by-one.");
    Console.WriteLine();

    var ticket = db.Tickets
        .OrderByDescending(t => t.TicketId)
        .FirstOrDefault();

    if (ticket == null) return;

    Console.WriteLine($"Loaded TicketId={ticket.TicketId} (no Include).");

    // Load join rows
    db.Entry(ticket).Collection(t => t.TicketTags).Load();

    Console.WriteLine($"TicketTags loaded: {ticket.TicketTags.Count}");

    // Load Tags for each join row (separate queries)
    foreach (var tt in ticket.TicketTags)
    {
        db.Entry(tt).Reference(x => x.Tag).Load();
        Console.WriteLine($" - Tag: {tt.Tag?.Name}");
    }

    Console.WriteLine("------------------------------------------------------");
    Console.WriteLine();
}