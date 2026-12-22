using System.ComponentModel.DataAnnotations;

namespace AcademicRecords.DataAccess;

public class Student
{
    [Display(Name = "Student number")]
    [Required, StringLength(16)]
    [RegularExpression("[A-Za-z0-9]+", ErrorMessage = "Use only letters and numbers.")]
    public string Id { get; set; } = "";

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    public ICollection<AcademicRecord> AcademicRecords { get; } = new List<AcademicRecord>();
}
