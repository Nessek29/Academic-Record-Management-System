using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.StudentManagement;

public class DetailsModel(StudentRecordContext db) : PageModel
{
    public Student Student { get; private set; } = new();

    public double? Average => Student.AcademicRecords.Average(record => record.Grade);

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var student = await db.Students.AsNoTracking()
            .Include(x => x.AcademicRecords).ThenInclude(record => record.Course)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (student is null) return NotFound();
        Student = student;
        return Page();
    }
}
