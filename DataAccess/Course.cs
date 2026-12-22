using System.ComponentModel.DataAnnotations;

namespace AcademicRecords.DataAccess;

public class Course
{
    [Display(Name = "Course code")]
    [Required, StringLength(16)]
    [RegularExpression("[A-Za-z0-9]+", ErrorMessage = "Use only letters and numbers.")]
    public string Code { get; set; } = "";

    [Required, StringLength(50)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Display(Name = "Hours per week"), Range(1, 40)]
    public int? HoursPerWeek { get; set; }

    // The column is decimal(6, 2), so 9999.99 is the most it can hold
    [Display(Name = "Fee"), Range(0, 9999.99), DataType(DataType.Currency)]
    public decimal? FeeBase { get; set; }

    public ICollection<AcademicRecord> AcademicRecords { get; } = new List<AcademicRecord>();
}
