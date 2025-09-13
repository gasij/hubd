using hubd.models;
using Microsoft.EntityFrameworkCore;

namespace hubd.Data // Пространство имен с большой буквы Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("students");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.FirstName)
                    .HasColumnName("first_name")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LastName)
                    .HasColumnName("last_name")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Patronymic)
                    .HasColumnName("patronymic")
                    .HasMaxLength(100);

                entity.Property(e => e.GroupNumber)
                    .HasColumnName("group_number")
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.RequestDescription)
                    .HasColumnName("request_description")
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.IsTaskCompleted)
                    .HasColumnName("is_task_completed")
                    .HasDefaultValue(false);

                entity.Property(e => e.TaskCompletedAt)
                    .HasColumnName("task_completed_at");

                entity.Property(e => e.TaskCompletionNotes)
                    .HasColumnName("task_completion_notes")
                    .HasMaxLength(1000);
            });

            modelBuilder.Entity<Student>().HasIndex(s => s.GroupNumber);
            modelBuilder.Entity<Student>().HasIndex(s => new { s.LastName, s.FirstName });
            modelBuilder.Entity<Student>().HasIndex(s => s.IsTaskCompleted);
        }
    }
}