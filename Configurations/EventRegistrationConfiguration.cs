using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.Configurations
{
    internal class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
    {
        public void Configure(EntityTypeBuilder<EventRegistration> entity)
        {
            entity.ToTable("EventRegistrations");

            entity.HasKey(er => new { er.AttendeeId, er.EventId });

            entity.Property(er => er.Note).IsRequired(false).HasMaxLength(1000);
            entity.Property(er => er.RegisteredAt)
                  .IsRequired()
                  .HasDefaultValueSql("GETUTCDATE()"); 

            entity.HasOne(er => er.Attendee)
                  .WithMany(a => a.Registrations)
                  .HasForeignKey(er => er.AttendeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(er => er.Event)
                  .WithMany(e => e.Registrations)
                  .HasForeignKey(er => er.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

        }
    }
}