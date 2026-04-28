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
    internal class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> entity)
        {
            entity.ToTable("Attendees");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.FullName).IsRequired().HasMaxLength(200);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(250);

            entity.HasIndex(a => a.Email)
                  .IsUnique()
                  .HasName("IX_Attendees_Email");

            
            entity.OwnsOne(a => a.HomeAddress, address =>
            {
                address.Property(ad => ad.Street)
                       .IsRequired().HasMaxLength(300).HasColumnName("Address_Street");
                address.Property(ad => ad.City)
                       .IsRequired().HasMaxLength(100).HasColumnName("Address_City");
                address.Property(ad => ad.Country)
                       .IsRequired().HasMaxLength(100).HasColumnName("Address_Country");
                address.Property(ad => ad.PostalCode)
                       .IsRequired().HasMaxLength(20).HasColumnName("Address_PostalCode");
            });



        }
    }
}
