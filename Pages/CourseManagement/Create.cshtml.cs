using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.CourseManagement;

public class CreateModel(StudentRecordContext db) : PageModel
{
    [BindProperty]
    public Course Course { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (await db.Courses.AnyAsync(x => x.Code == Course.Code))
        {
            ModelState.AddModelError("Course.Code", "This course code is already used.");
            return Page();
        }
        db.Courses.Add(Course);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Added {Course.Title}.";
        return RedirectToPage("Index");
    }
}
