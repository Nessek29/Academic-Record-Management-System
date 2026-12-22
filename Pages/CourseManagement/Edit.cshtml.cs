using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.CourseManagement;

public class EditModel(StudentRecordContext db) : PageModel
{
    [BindProperty]
    public Course Course { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return NotFound();
        Course = course;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        // The key comes from the address and can't be changed by the form
        Course.Code = id;
        ModelState.Remove("Course.Code");
        if (!ModelState.IsValid) return Page();

        var saved = await db.Courses.FindAsync(id);
        if (saved is null) return NotFound();
        Course.Code = saved.Code;
        db.Entry(saved).CurrentValues.SetValues(Course);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Saved {saved.Title}.";
        return RedirectToPage("Index");
    }
}
