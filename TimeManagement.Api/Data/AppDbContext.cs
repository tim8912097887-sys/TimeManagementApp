using Microsoft.EntityFrameworkCore;
using TimeManagement.Api.Entities.Tasks;

namespace TimeManagement.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("tasks", t =>
            {
                t.HasCheckConstraint(
                    "CK_tasks_priority",
                    "priority IN ('HIGH', 'MEDIUM', 'LOW')");

                t.HasCheckConstraint(
                    "CK_tasks_status",
                    "status IN ('PENDING', 'IN_PROGRESS', 'COMPLETED')");
            });
            entity.ToTable("tasks");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedNever(); // 若由應用程式產生 Guid.CreateVersion7() / Guid.NewGuid()

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Priority)
                .HasColumnName("priority")
                .HasMaxLength(10)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(e => e.EstimatedDuration)
                .HasColumnName("estimated_duration");

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(e => e.DeletedAt)
                .HasColumnName("deleted_at");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            // 常見的軟刪除全域過濾（若查詢時需要包含已刪除資料，改用 IgnoreQueryFilters()）
            entity.HasQueryFilter(e => e.DeletedAt == null);

        });
    }
}