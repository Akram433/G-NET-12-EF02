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
    internal class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> entity)
        {
            entity.ToTable("Events");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Description).IsRequired().HasColumnType("nvarchar(max)");
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired(false);    
            entity.Property(e => e.MaxAttendees).IsRequired();

            
            entity.Property<DateTime>("CreatedAt")
                  .HasDefaultValueSql("GETUTCDATE()")
                  .ValueGeneratedOnAdd();

            entity.Property<DateTime>("UpdatedAt")
                  .HasDefaultValueSql("GETUTCDATE()")
                  .ValueGeneratedOnAddOrUpdate();

            entity.HasIndex(e => e.StartDate).HasName("IX_Events_StartDate");
            entity.HasIndex(e => e.OrganizerId).HasName("IX_Events_OrganizerId");

            entity.HasOne(e => e.Organizer)
                  .WithMany(o => o.Events)
                  .HasForeignKey(e => e.OrganizerId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ParentEvent)
                  .WithMany(e => e.Sessions)
                  .HasForeignKey(e => e.ParentEventId)
                  .IsRequired(false)          
                  .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
