using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AcademicRecords.Pages.AcademicRecordManagement;

public class CreateModel(StudentRecordContext db) : PageModel
{
    [BindProperty]
    public AcademicRecord AcademicRecord { get; set; } = new();

    public List<SelectListItem> Courses { get; private set; } = [];
    public List<SelectListItem> Students { get; private set; } = [];

    public Task OnGetAsync() => LoadListsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid) await CheckAsync();
        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return Page();
        }

        // Copy only the fields on the form, so a request can't also create a course or student
        db.AcademicRecords.Add(new AcademicRecord
        {
            StudentId = AcademicRecord.StudentId,
            CourseCode = AcademicRecord.CourseCode,
            Grade = AcademicRecord.Grade
        });
        await db.SaveChangesAsync();
        TempData["Message"] = "Added the record.";
        return RedirectToPage("Index");
    }

    private async Task CheckAsync()
    {
        if (!await db.Students.AnyAsync(student => student.Id == AcademicRecord.StudentId))
            ModelState.AddModelError("AcademicRecord.StudentId", "Choose a student.");
        if (!await db.Courses.AnyAsync(course => course.Code == AcademicRecord.CourseCode))
            ModelState.AddModelError("AcademicRecord.CourseCode", "Choose a course.");
        if (await db.AcademicRecords.FindAsync(AcademicRecord.StudentId, AcademicRecord.CourseCode) is not null)
            ModelState.AddModelError("", "This student already has a record for this course. Edit that one instead.");
    }

    private async Task LoadListsAsync()
    {
        Courses = await db.Courses.OrderBy(course => course.Code)
            .Select(course => new SelectListItem(course.Code + " " + course.Title, course.Code)).ToListAsync();
        Students = await db.Students.OrderBy(student => student.Name)
            .Select(student => new SelectListItem(student.Name + " (" + student.Id + ")", student.Id)).ToListAsync();
    }
}
