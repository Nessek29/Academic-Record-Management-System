using System.ComponentModel.DataAnnotations;

namespace AcademicRecords.DataAccess;

/// <summary>One student in one course. The two IDs together are the key.</summary>
public class AcademicRecord
{
    [Display(Name = "Course")]
    [Required(ErrorMessage = "Choose a course.")]
    public string CourseCode { get; set; } = "";

    [Display(Name = "Student")]
    [Required(ErrorMessage = "Choose a student.")]
    public string StudentId { get; set; } = "";

    [Range(0, 100), DisplayFormat(NullDisplayText = "Not graded")]
    public int? Grade { get; set; }

    // Nullable, so a form doesn't have to send a whole course and student to be valid
    public Course? Course { get; set; }

    public Student? Student { get; set; }
}
