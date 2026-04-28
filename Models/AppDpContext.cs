using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ConsoleApp1.Models;
using ConsoleApp1.Configurations;


namespace ConsoleApp1.Models
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Organizer>()
                .HasOne(o => o.Profile)
                .WithOne(p => p.Organizer)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

           
            modelBuilder.Entity<Badge>(entity =>
            {
                entity.ToTable("Badges");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.BadgeNumber).IsRequired().HasMaxLength(50);
                entity.HasIndex(b => b.BadgeNumber)
                      .IsUnique().HasName("IX_Badges_BadgeNumber");
                entity.Property(b => b.IssuedDate).IsRequired();
                entity.Property(b => b.Tier)
                      .IsRequired().HasConversion<string>().HasMaxLength(20);
                entity.HasOne(b => b.Attendee)
                      .WithOne(a => a.Badge)
                      .HasForeignKey<Badge>(b => b.AttendeeId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

        }
    }
}
