using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.CourseManagement;

public class DeleteModel(StudentRecordContext db) : PageModel
{
    public Course Course { get; private set; } = new();

    public int RecordCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(string id) => await LoadAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (RecordCount > 0) return Page(); // the page explains why it can't be deleted

        db.Courses.Remove(Course);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Something started using it after we looked
            ModelState.AddModelError("", "This course is still in use, so it was not deleted.");
            return Page();
        }
        TempData["Message"] = $"Deleted {Course.Title}.";
        return RedirectToPage("Index");
    }

    private async Task<bool> LoadAsync(string id)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return false;
        Course = course;
        RecordCount = await db.AcademicRecords.CountAsync(record => record.CourseCode == course.Code);
        return true;
    }
}
