using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.CourseManagement;

public class DetailsModel(StudentRecordContext db) : PageModel
{
    public Course Course { get; private set; } = new();

    public double? Average => Course.AcademicRecords.Average(record => record.Grade);

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var course = await db.Courses.AsNoTracking()
            .Include(x => x.AcademicRecords).ThenInclude(record => record.Student)
            .FirstOrDefaultAsync(x => x.Code == id);
        if (course is null) return NotFound();
        Course = course;
        return Page();
    }
}
