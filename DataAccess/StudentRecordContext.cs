using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.DataAccess;

public class StudentRecordContext(DbContextOptions<StudentRecordContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<AcademicRecord> AcademicRecords => Set<AcademicRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().ToTable("Student");

        modelBuilder.Entity<Course>(course =>
        {
            course.ToTable("Course");
            course.HasKey(c => c.Code);
            course.Property(c => c.FeeBase).HasPrecision(6, 2);
        });

        modelBuilder.Entity<AcademicRecord>(record =>
        {
            record.ToTable("AcademicRecord");
            record.HasKey(r => new { r.StudentId, r.CourseCode });

            // Restrict: deleting a student or course must never silently delete grades
            record.HasOne(r => r.Student).WithMany(s => s.AcademicRecords)
                .HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.Restrict);
            record.HasOne(r => r.Course).WithMany(c => c.AcademicRecords)
                .HasForeignKey(r => r.CourseCode).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
