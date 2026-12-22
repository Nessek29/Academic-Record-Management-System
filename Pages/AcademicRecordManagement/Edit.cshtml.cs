using System.ComponentModel.DataAnnotations;
using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.Pages.AcademicRecordManagement;

public class EditModel(StudentRecordContext db) : PageModel
{
    [BindProperty, Range(0, 100)]
    public int? Grade { get; set; }

    public AcademicRecord Record { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(string studentId, string courseCode)
    {
        if (await FindAsync(studentId, courseCode) is not { } record) return NotFound();
        Record = record;
        Grade = record.Grade;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string studentId, string courseCode)
    {
        if (await FindAsync(studentId, courseCode) is not { } record) return NotFound();
        Record = record;
        if (!ModelState.IsValid) return Page();

        record.Grade = Grade;
        await db.SaveChangesAsync();
        TempData["Message"] = "Saved the grade.";
        return RedirectToPage("Index");
    }

    private Task<AcademicRecord?> FindAsync(string studentId, string courseCode) =>
        db.AcademicRecords.Include(record => record.Course).Include(record => record.Student)
            .FirstOrDefaultAsync(record => record.StudentId == studentId && record.CourseCode == courseCode);
}
