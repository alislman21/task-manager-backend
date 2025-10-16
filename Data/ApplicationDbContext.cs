using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Step> Steps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User => TaskItem (1-to-many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Tasks)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade); // if a user is deleted, delete their tasks

            // TaskItem <=> Tag (many-to-many)
            modelBuilder.Entity<TaskItem>()
                .HasMany(t => t.Tags)
                .WithMany(t => t.TaskItems)
                .UsingEntity(j => j.ToTable("TaskItemTags"));


            // TaskItem => Step (1-to-many)
            modelBuilder.Entity<TaskItem>()
                .HasMany(t => t.Steps)
                .WithOne(t => t.TaskItem)
                .HasForeignKey(t => t.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade); // if Task deleted, delete their steps 

            // Store enums as strings
            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .HasConversion<string>();

        }
    }
}
