using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.Pages.AcademicRecordManagement;

public class DeleteModel(StudentRecordContext db) : PageModel
{
    public AcademicRecord Record { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(string studentId, string courseCode)
    {
        if (await FindAsync(studentId, courseCode) is not { } record) return NotFound();
        Record = record;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string studentId, string courseCode)
    {
        if (await FindAsync(studentId, courseCode) is not { } record) return NotFound();
        db.AcademicRecords.Remove(record);
        await db.SaveChangesAsync();
        TempData["Message"] = "Deleted the record.";
        return RedirectToPage("Index");
    }

    private Task<AcademicRecord?> FindAsync(string studentId, string courseCode) =>
        db.AcademicRecords.Include(record => record.Course).Include(record => record.Student)
            .FirstOrDefaultAsync(record => record.StudentId == studentId && record.CourseCode == courseCode);
}
