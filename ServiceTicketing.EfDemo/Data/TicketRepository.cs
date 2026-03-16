using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ServiceTicketing.EfDemo.Data;
using ServiceTicketing.EfDemo.Models;
using System.Collections.Generic;
using System.Linq;

namespace ServiceTicketing.EfDemo.Repositories;

public class TicketRepository
{
    private readonly ServiceTicketingContext _context;

    public TicketRepository(ServiceTicketingContext context)
    {
        _context = context;
    }
    public List<Ticket> GetAllTickets()
    {
        return _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Category)
            .Include(t => t.TicketTags)
                .ThenInclude(tt => tt.Tag)
            .ToList();
    }

    public List<Ticket> GetAllTicketsNoTracking()
    {
        return _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Category)
            .Include(t => t.TicketTags)
                .ThenInclude(tt => tt.Tag)
                .AsNoTracking()
            .ToList();
    }

    public Ticket? GetTicketById(int id)
    {
        return _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Category)
            .Include(t => t.TicketTags)
                .ThenInclude(tt => tt.Tag)
            .FirstOrDefault(t => t.TicketId == id);
    }
    public List<Ticket> GetTicketsByStatus(string status)
    {
        return _context.Tickets
            .FromSqlRaw("EXEC dbo.GetTicketsByStatus @Status",
                new SqlParameter("@Status", status))
            .ToList();
    }
    public List<Ticket> GetTicketsByStatusReadOnly(string status)
    {
        return _context.Tickets
            .FromSqlRaw("EXEC dbo.GetTicketsByStatus @Status",
                new SqlParameter("@Status", status))
            .AsNoTracking()
            .ToList();
    }
    public void AddTicket(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        _context.SaveChanges();
    }
    public void UpdateTicket(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        _context.SaveChanges();
    }

    public void DeleteTicket(int id)
    {
        var ticket = _context.Tickets.Find(id);

        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            _context.SaveChanges();
        }
    }

    public void CloseTicket(Ticket ticket)
    {
        _context.Database.ExecuteSqlRaw("Exec dbo.CloseTicket @Id",
            new SqlParameter("@Id", ticket.TicketId));
        _context.Entry(ticket).Reload();
    }
}