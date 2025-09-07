using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
          : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Grade> Grades => Set<Grade>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>()
         .HasOne(c => c.Instructor)
         .WithMany(u => u.CoursesTaught)
         .HasForeignKey(c => c.InstructorId)
         .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
                b.Property(u => u.LastName).HasMaxLength(50).IsRequired();
                b.Property(u => u.Email).HasMaxLength(200).IsRequired();
                b.Property(u => u.Role).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Course>(b =>
            {
                b.HasKey(c => c.Id);
                b.Property(c => c.Name).HasMaxLength(100).IsRequired();
                b.Property(c => c.Description).HasMaxLength(500).IsRequired();
                b.Property(c => c.Category).IsRequired();
            });

            modelBuilder.Entity<Session>(e =>
            {
                e.HasOne(s => s.Course)
                 .WithMany(c => c.Sessions)
                 .HasForeignKey(s => s.CourseId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.Property(s => s.StartDate).IsRequired();
                e.Property(s => s.EndDate).IsRequired();
            });

            modelBuilder.Entity<Grade>(e =>
            {
                e.HasOne(g => g.Session)
                 .WithMany(s => s.Grades)
                 .HasForeignKey(g => g.SessionId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(g => g.Trainee)
                 .WithMany(u => u.Grades)
                 .HasForeignKey(g => g.TraineeId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.Property(g => g.Value).IsRequired();
            });
        }
    }
}
