using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.StudentManagement;

public class IndexModel(StudentRecordContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Student> Students { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Students.AsNoTracking().Include(x => x.AcademicRecords).AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var words = Search.Trim();
            query = query.Where(x => x.Name.Contains(words) || x.Id.Contains(words));
        }
        Students = await query.OrderBy(x => x.Id).ToListAsync();
    }
}
