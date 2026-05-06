using G_NET_12_EF02.Configurations;
using G_NET_12_EF02.Models;
using Microsoft.EntityFrameworkCore;

namespace G_NET_12_EF02.Data;

public class EventHubDbContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EventConfiguration());
        modelBuilder.ApplyConfiguration(new RegistrationConfiguration());

        // Fluent API
        modelBuilder.Entity<Organizer>(entity =>
        {
            entity.ToTable("Organizers");

            entity.HasKey(o => o.Id);

            entity.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(o => o.CompanyName)
                .HasMaxLength(200);

            entity.Property(o => o.IsVerified)
                .IsRequired()
                .HasDefaultValue(false);
        });
        modelBuilder.Entity<OrganizerProfile>(entity =>
        {
            entity.ToTable("OrganizerProfiles");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Bio)
                .HasMaxLength(1000);

            entity.Property(p => p.WebsiteUrl)
                .HasMaxLength(300);

            entity.Property(p => p.LogoUrl)
                .HasMaxLength(300);

            entity.HasOne(p => p.Organizer)
                .WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Data Annotations
        modelBuilder.Entity<Badge>(entity =>
        {
            entity.HasIndex(b => b.AttendeeId).IsUnique();
            entity.HasIndex(b => b.BadgeNumber).IsUnique();

            entity.Property(b => b.Tier)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}
