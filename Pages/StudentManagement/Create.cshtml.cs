using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.StudentManagement;

public class CreateModel(StudentRecordContext db) : PageModel
{
    [BindProperty]
    public Student Student { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (await db.Students.AnyAsync(x => x.Id == Student.Id))
        {
            ModelState.AddModelError("Student.Id", "This student number is already used.");
            return Page();
        }
        db.Students.Add(Student);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Added {Student.Name}.";
        return RedirectToPage("Index");
    }
}
