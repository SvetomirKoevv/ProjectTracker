using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using ProjectTracker.Core.Models;

namespace ProjectTracker.Core.Persistance;

public class AppDbContext : DbContext
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Team> Teams { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public AppDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-RD8LV0K;User ID=svetomir;Password=svetomir;DataBase=ProjectTrackerDb;Encrypt=False;TrustServerCertificate=True;");
        }
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Project>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Project>()
            .Property(p => p.Description)
            .HasMaxLength(500);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.Creator)
            .WithMany()
            .HasForeignKey(p => p.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasKey(t => t.Id);

        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<TaskItem>()
            .HasOne<Project>()
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .HasMany<TaskItem>()
            .WithMany(ts => ts.Assignees)
            .UsingEntity<TaskAssignee>(
                u => u
                        .HasOne(sa => sa.TaskItem)
                        .WithMany()
                        .HasForeignKey(sa => sa.TaskItemId),

                u => u
                        .HasOne(sa => sa.User)
                        .WithMany()
                        .HasForeignKey(sa => sa.UserId),

                u => u.HasKey(sa => new { sa.TaskItemId, sa.UserId })
            );

        modelBuilder.Entity<Team>()
            .HasOne(t => t.Leader)
            .WithMany()
            .HasForeignKey(t => t.LeaderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Team>()
            .HasIndex(t => t.Name);

        modelBuilder.Entity<Team>()
            .HasMany(t => t.Users)
            .WithMany()
            .UsingEntity<TeamMember>(
                u => u.HasOne(tm => tm.User).WithMany().HasForeignKey(tm => tm.UserId),
                t => t.HasOne(tm => tm.Team).WithMany().HasForeignKey(tm => tm.TeamId),
                tm => tm.HasKey(x => new { x.TeamId, x.UserId })
        );

        modelBuilder.Entity<Project>()
            .HasOne(p => p.Team)
            .WithMany()
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
