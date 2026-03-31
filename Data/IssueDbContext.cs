using Microsoft.EntityFrameworkCore;
using IssueTracker.Models;

namespace IssueTracker.Data;

public class IssueDbContext : DbContext
{
    public IssueDbContext(DbContextOptions<IssueDbContext> options) : base(options)
    {
    }

    public DbSet<Issue> Issues { get; set; }
    public DbSet<IssueComment> IssueComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Issue>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
            entity.Property(e => e.AssignedTo).HasMaxLength(100);
            entity.HasMany(e => e.Comments)
                  .WithOne(c => c.Issue)
                  .HasForeignKey(c => c.IssueId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<IssueComment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Comment).IsRequired().HasColumnType("nvarchar(max)");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
        });
    }
}