using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace AcademicRecords.Pages.StudentManagement;

public class EditModel(StudentRecordContext db) : PageModel
{
    [BindProperty]
    public Student Student { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();
        Student = student;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        // The key comes from the address and can't be changed by the form
        Student.Id = id;
        ModelState.Remove("Student.Id");
        if (!ModelState.IsValid) return Page();

        var saved = await db.Students.FindAsync(id);
        if (saved is null) return NotFound();
        Student.Id = saved.Id;
        db.Entry(saved).CurrentValues.SetValues(Student);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Saved {saved.Name}.";
        return RedirectToPage("Index");
    }
}
