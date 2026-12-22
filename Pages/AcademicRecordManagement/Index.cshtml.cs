using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.Pages.AcademicRecordManagement;

public class IndexModel(StudentRecordContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Course { get; set; }

    public List<Course> Courses { get; private set; } = [];
    public List<AcademicRecord> Records { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Courses = await db.Courses.AsNoTracking().OrderBy(course => course.Code).ToListAsync();

        var query = db.AcademicRecords.AsNoTracking()
            .Include(record => record.Course).Include(record => record.Student).AsQueryable();
        if (!string.IsNullOrEmpty(Course)) query = query.Where(record => record.CourseCode == Course);
        Records = await query.OrderBy(record => record.Student!.Name).ThenBy(record => record.CourseCode).ToListAsync();
    }
}
