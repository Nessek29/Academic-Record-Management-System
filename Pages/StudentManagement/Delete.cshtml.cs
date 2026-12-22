using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.StudentManagement;

public class DeleteModel(StudentRecordContext db) : PageModel
{
    public Student Student { get; private set; } = new();

    public int RecordCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(string id) => await LoadAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (RecordCount > 0) return Page(); // the page explains why it can't be deleted

        db.Students.Remove(Student);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Something started using it after we looked
            ModelState.AddModelError("", "This student is still in use, so it was not deleted.");
            return Page();
        }
        TempData["Message"] = $"Deleted {Student.Name}.";
        return RedirectToPage("Index");
    }

    private async Task<bool> LoadAsync(string id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return false;
        Student = student;
        RecordCount = await db.AcademicRecords.CountAsync(record => record.StudentId == student.Id);
        return true;
    }
}
