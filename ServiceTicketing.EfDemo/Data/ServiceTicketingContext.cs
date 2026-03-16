using Microsoft.EntityFrameworkCore;
using ServiceTicketing.EfDemo.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ServiceTicketing.EfDemo.Data;

public class ServiceTicketingContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Tag> Tags { get; set; }
    public DbSet<TicketTag> TicketTags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // NOTE: Replace the connection string to match your SQL Server environment.
        optionsBuilder
            .UseSqlServer(
                "Server=(localDB)\\MSSQLLocalDB;Database=IT410_ServiceTicketing_EfDemo;Trusted_Connection=True;TrustServerCertificate=True"
            );
            //.EnableSensitiveDataLogging()
            //.LogTo(Console.WriteLine);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Week 6: Minimal, intentional Fluent API configuration (no relationships yet).

        // Ticket → User (many tickets belong to one user)
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tickets)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ticket → Category (many tickets belong to one category)
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tickets)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // NOTE: Many-to-many configuration will be added in Phase 2.

        // TicketTag composite primary key (TicketId + TagId)
        modelBuilder.Entity<TicketTag>()
            .HasKey(tt => new { tt.TicketId, tt.TagId });

        // TicketTag → Ticket (many join rows belong to one Ticket)
        modelBuilder.Entity<TicketTag>()
            .HasOne(tt => tt.Ticket)
            .WithMany(t => t.TicketTags)
            .HasForeignKey(tt => tt.TicketId);

        // TicketTag → Tag (many join rows belong to one Tag)
        modelBuilder.Entity<TicketTag>()
            .HasOne(tt => tt.Tag)
            .WithMany(t => t.TicketTags)
            .HasForeignKey(tt => tt.TagId);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName)
                  .IsRequired();

            entity.Property(u => u.Email)
                  .IsRequired()
                  .HasMaxLength(255);

            entity.Property(u => u.CreatedOn)
                  .IsRequired();

            entity.Property(u => u.PhoneNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            // Description intentionally optional
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.Property(t => t.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(t => t.Description)
                  .IsRequired();

            entity.Property(t => t.Status)
                  .IsRequired()
                  .HasMaxLength(30);

            entity.Property(t => t.Priority)
                  .IsRequired()
                  .HasMaxLength(30);

            entity.Property(t => t.CreatedOn)
                  .IsRequired();
        });
    }
}