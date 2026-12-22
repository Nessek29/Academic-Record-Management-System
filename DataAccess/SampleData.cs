using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.DataAccess;

public static class SampleData
{
    /// <summary>Creates the database if there is none. Never changes one that has data.</summary>
    public static async Task CreateAsync(StudentRecordContext db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Students.AnyAsync() || await db.Courses.AnyAsync()) return;

        db.Courses.AddRange(
            new Course { Code = "CST0001", Title = "Web Programming", HoursPerWeek = 4, FeeBase = 450 },
            new Course { Code = "CST0002", Title = "Introduction to Computer Programming", HoursPerWeek = 6, FeeBase = 650 },
            new Course { Code = "CST0003", Title = "Web Programming I", HoursPerWeek = 4, FeeBase = 450 },
            new Course { Code = "CST0004", Title = "Introduction to Database Systems", HoursPerWeek = 8, FeeBase = 850 },
            new Course { Code = "CST0005", Title = "Achieving Success in Changing Environments", HoursPerWeek = 5, FeeBase = 550 },
            new Course { Code = "CST0006", Title = "Math Fundamentals", HoursPerWeek = 4, FeeBase = 450 },
            new Course { Code = "CST0007", Title = "Database Systems", HoursPerWeek = 6, FeeBase = 650 },
            new Course { Code = "CST0008", Title = "Web Programming II", HoursPerWeek = 3, FeeBase = 350 },
            new Course { Code = "CST0009", Title = "Network Operating Systems", HoursPerWeek = 6, FeeBase = 650 },
            new Course { Code = "CST0010", Title = "Web Imaging and Animations", HoursPerWeek = 4, FeeBase = 450 },
            new Course { Code = "CST0011", Title = "Communications I", HoursPerWeek = 8, FeeBase = 850 },
            new Course { Code = "CST0012", Title = "Web Programming Languages I", HoursPerWeek = 6, FeeBase = 650 });
        db.Students.AddRange(
            new Student { Id = "S0001", Name = "Wei Gong" },
            new Student { Id = "S0002", Name = "John Smith" },
            new Student { Id = "S0003", Name = "Adam Smith" },
            new Student { Id = "S0004", Name = "Jane Doe" },
            new Student { Id = "S0006", Name = "Mary Davison" },
            new Student { Id = "S0008", Name = "Peter Robinson" },
            new Student { Id = "S0011", Name = "Mary Robinson" },
            new Student { Id = "S0012", Name = "Stephen Harp" });
        db.AcademicRecords.AddRange(
            new AcademicRecord { StudentId = "S0001", CourseCode = "CST0001", Grade = 70 },
            new AcademicRecord { StudentId = "S0001", CourseCode = "CST0002", Grade = 90 },
            new AcademicRecord { StudentId = "S0002", CourseCode = "CST0003", Grade = 70 },
            new AcademicRecord { StudentId = "S0003", CourseCode = "CST0005", Grade = 80 },
            new AcademicRecord { StudentId = "S0004", CourseCode = "CST0005", Grade = 90 },
            new AcademicRecord { StudentId = "S0006", CourseCode = "CST0005", Grade = 89 },
            new AcademicRecord { StudentId = "S0008", CourseCode = "CST0005", Grade = 85 },
            new AcademicRecord { StudentId = "S0011", CourseCode = "CST0001", Grade = 88 },
            new AcademicRecord { StudentId = "S0012", CourseCode = "CST0003", Grade = 65 });
        await db.SaveChangesAsync();
    }
}
