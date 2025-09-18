using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;


namespace SchoolApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }
        public DbSet<Fees> Fees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<Notice> Notices { get; set; }
        public DbSet<Transport> Transports { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent cascade delete on Result → Student
            modelBuilder.Entity<Result>()
                .HasOne(r => r.Student)
                .WithMany(s => s.Results)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict); // No automatic delete

            // Prevent cascade delete on Result → Subject
            modelBuilder.Entity<Result>()
                .HasOne(r => r.Subject)
                .WithMany()
                .HasForeignKey(r => r.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent cascade delete on Result → Exam
            //modelBuilder.Entity<Result>()
            //    .HasOne(r => r.Exam)
            //    .WithMany()
            //    .HasForeignKey(r => r.ExamId)
            //    .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Result>()
.HasOne(r => r.Exam)
.WithMany(e => e.Results)
.HasForeignKey(r => r.ExamId)
.OnDelete(DeleteBehavior.Restrict);
        }

    }
}
