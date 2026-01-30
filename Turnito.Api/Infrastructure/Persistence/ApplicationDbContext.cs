using Microsoft.EntityFrameworkCore;
using Turnito.Domain.Entities;

namespace Turnito.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Appointment> Appointments => Set<Appointment>();



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🔹 Service mapping
        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("services");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(s => s.DurationInMinutes)
                  .IsRequired();
        });

        // 🔹 Schedule mapping
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.ToTable("schedules");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.DayOfWeek)
                  .IsRequired();

            // Value Object mapping
            entity.OwnsOne(s => s.WorkingHours, wh =>
            {
                wh.Property(p => p.Start)
                  .HasColumnName("StartTime")
                  .IsRequired();

                wh.Property(p => p.End)
                  .HasColumnName("EndTime")
                  .IsRequired();
            });
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("appointments");

            entity.HasKey(a => a.Id);

            entity.Property(a => a.ServiceId)
                  .IsRequired();

            entity.Property(a => a.Date)
                  .IsRequired();

            entity.Property(a => a.ClientName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.OwnsOne(a => a.TimeRange, tr =>
            {
                tr.Property(p => p.Start)
                  .HasColumnName("StartTime")
                  .IsRequired();

                tr.Property(p => p.End)
                  .HasColumnName("EndTime")
                  .IsRequired();
            });
        });

    }
}
