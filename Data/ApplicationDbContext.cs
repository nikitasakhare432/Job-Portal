using Microsoft.EntityFrameworkCore;
using JobPortalSystem.Models;

namespace JobPortalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: table naming (clean DB structure)
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Job>().ToTable("Jobs");
            modelBuilder.Entity<Application>().ToTable("Applications");
        }
    }
}