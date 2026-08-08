using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Data;

/// <summary>
/// EF Core database context for the Task Manager API.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----- User -----
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("User");

            entity.Property(u => u.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // ----- TaskItem -----
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(t => t.DueDate)
                .IsRequired(false);

            entity.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed one placeholder "system" user so pre-auth tasks (if any) still
        // have a valid FK target. NOT a real login-capable account in normal
        // use - its password is a known placeholder, not a secret.
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Username = "system",
            Email = "system@taskmanager.local",
            PasswordHash = "$2b$12$YI3oyLwYr9fcMkVZanC/KuZrIh00o5SzO04OzTRcpZY0XddgKyb06", // "ChangeMe123!"
            Role = "System",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
