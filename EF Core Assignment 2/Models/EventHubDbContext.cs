using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_2.Models
{
    internal class EventHubDbContext:DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Attendee> Attendees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EFCoreEventHub;Trusted_Connection=True;TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organizer>().HasMany(o=>o.Events)
                                            .WithOne(e=>e.Organizer)
                                            .HasForeignKey(e=>e.OrganizerId);
            modelBuilder.Entity<OrganizerProfile>().HasOne(o => o.Organizer)
                                                   .WithOne(op => op.Profile)
                                                   .HasForeignKey<OrganizerProfile>(op => op.OrganizerId);
            modelBuilder.Entity<Event>().HasOne(e=>e.ParentEvent)
                                        .WithMany(e=>e.Sessions)
                                        .HasForeignKey(e=>e.ParentEventId);
            modelBuilder.Entity<Attendee>().HasOne(a => a.Badge)
                                           .WithOne(b => b.Attendee)
                                           .HasForeignKey<Badge>(b => b.AttendeeId);
            modelBuilder.Entity<Registration>().HasKey(r => new
            {
                r.AttendeeId,
                r.EventId
            });
            modelBuilder.Entity<Registration>().HasOne(r => r.Attendee)
                                               .WithMany(a => a.Registrations)
                                               .HasForeignKey(r => r.AttendeeId);
            modelBuilder.Entity<Registration>().HasOne(r => r.Event)
                                               .WithMany(e => e.Registrations)
                                               .HasForeignKey(r => r.EventId);
            modelBuilder.Entity<Event>().Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Event>().Property<DateTime>("ModifiedAt");
        }

    }
}
