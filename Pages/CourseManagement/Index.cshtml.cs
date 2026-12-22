using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.CourseManagement;

public class IndexModel(StudentRecordContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Course> Courses { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Courses.AsNoTracking().Include(x => x.AcademicRecords).AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var words = Search.Trim();
            query = query.Where(x => x.Title.Contains(words) || x.Code.Contains(words));
        }
        Courses = await query.OrderBy(x => x.Code).ToListAsync();
    }
}
