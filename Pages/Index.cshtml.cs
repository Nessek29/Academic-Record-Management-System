using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.Pages;

public class IndexModel(StudentRecordContext db) : PageModel
{
    public int Students { get; private set; }
    public int Courses { get; private set; }
    public int Records { get; private set; }
    public int NotGraded { get; private set; }

    public async Task OnGetAsync()
    {
        Students = await db.Students.CountAsync();
        Courses = await db.Courses.CountAsync();
        Records = await db.AcademicRecords.CountAsync();
        NotGraded = await db.AcademicRecords.CountAsync(record => record.Grade == null);
    }
}
