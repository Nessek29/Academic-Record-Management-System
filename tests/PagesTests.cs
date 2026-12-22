using System.Net;
using System.Text.RegularExpressions;
using AcademicRecords.DataAccess;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace AcademicRecords.Tests;

/// <summary>Runs the real app and uses its pages like a browser, with a new in-memory database for each test.</summary>
public sealed class PagesTests : IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly WebApplicationFactory<Program> app;
    private readonly HttpClient browser;

    public PagesTests()
    {
        connection.Open();
        app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseEnvironment("Development");
            host.ConfigureServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<StudentRecordContext>>();
                services.AddDbContext<StudentRecordContext>(options => options.UseSqlite(connection));
            });
        });
        browser = app.CreateClient();
    }

    public void Dispose()
    {
        browser.Dispose();
        app.Dispose();
        connection.Dispose();
    }

    // Opens the page, then sends its form
    private Task<string> SubmitAsync(string page, params (string Name, string Value)[] fields) =>
        SubmitAsync(page, page, fields);

    private async Task<string> SubmitAsync(string page, string formPage, (string Name, string Value)[] fields)
    {
        var html = await browser.GetStringAsync(formPage);
        var token = Regex.Match(html, "__RequestVerificationToken.*?value=\"(.*?)\"").Groups[1].Value;
        var form = fields.Append(("__RequestVerificationToken", token))
            .Select(field => KeyValuePair.Create(field.Item1, field.Item2));
        var response = await browser.PostAsync(page, new FormUrlEncodedContent(form));
        response.EnsureSuccessStatusCode();
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    private T Query<T>(Func<StudentRecordContext, T> query)
    {
        using var scope = app.Services.CreateScope();
        return query(scope.ServiceProvider.GetRequiredService<StudentRecordContext>());
    }

    [Fact]
    public async Task Every_link_on_the_lists_opens()
    {
        foreach (var list in new[] { "/", "/StudentManagement", "/CourseManagement", "/AcademicRecordManagement" })
        {
            var html = await browser.GetStringAsync(list);
            var links = Regex.Matches(html, "<a[^>]*href=\"(/[^\"]*)\"").Select(match => match.Groups[1].Value).Distinct();
            foreach (var link in links)
                Assert.Equal((link, HttpStatusCode.OK), (link, (await browser.GetAsync(link)).StatusCode));
        }
    }

    [Fact]
    public async Task Adds_edits_and_deletes_one_record_without_touching_others()
    {
        // S0001 already has two other records
        const string record = "/S0001/CST0009";
        Assert.Contains("Added the record", await SubmitAsync("/AcademicRecordManagement/Create",
            ("AcademicRecord.StudentId", "S0001"), ("AcademicRecord.CourseCode", "CST0009"), ("AcademicRecord.Grade", "")));
        Assert.Null(Query(db => db.AcademicRecords.Find("S0001", "CST0009"))!.Grade);

        Assert.Contains("Saved the grade", await SubmitAsync("/AcademicRecordManagement/Edit" + record, ("Grade", "77")));
        Assert.Equal([70, 90, 77], Query(db => db.AcademicRecords.Where(r => r.StudentId == "S0001")
            .OrderBy(r => r.CourseCode).Select(r => r.Grade).ToList()));

        await SubmitAsync("/AcademicRecordManagement/Delete" + record);
        Assert.Equal(2, Query(db => db.AcademicRecords.Count(r => r.StudentId == "S0001")));
    }

    [Theory]
    [InlineData("S0001", "CST0001", "50", "already has a record")]
    [InlineData("S0001", "CST0009", "101", "between 0 and 100")]
    [InlineData("nobody", "CST0009", "50", "Choose a student.")]
    [InlineData("", "", "", "Choose a course.")]
    public async Task Explains_why_a_record_was_not_added(string student, string course, string grade, string message)
    {
        var html = await SubmitAsync("/AcademicRecordManagement/Create", ("AcademicRecord.StudentId", student),
            ("AcademicRecord.CourseCode", course), ("AcademicRecord.Grade", grade));
        Assert.Contains(message, html);
        Assert.Contains("Wei Gong", html); // the lists are still filled
        Assert.Equal(9, Query(db => db.AcademicRecords.Count()));
    }

    [Fact]
    public async Task A_grade_outside_0_to_100_is_not_saved()
    {
        Assert.Contains("between 0 and 100", await SubmitAsync("/AcademicRecordManagement/Edit/S0001/CST0001", ("Grade", "-1")));
        Assert.Equal(70, Query(db => db.AcademicRecords.Find("S0001", "CST0001"))!.Grade);
    }

    [Fact]
    public async Task Adds_edits_and_deletes_a_student()
    {
        Assert.Contains("Added Zoë", await SubmitAsync("/StudentManagement/Create", ("Student.Id", "S0099"), ("Student.Name", "Zoë")));
        await SubmitAsync("/StudentManagement/Edit/S0099", ("Student.Name", "Zoë B"), ("Student.Id", "S0001"));
        Assert.Equal("Zoë B", Query(db => db.Students.Find("S0099"))!.Name);
        Assert.Equal("Wei Gong", Query(db => db.Students.Find("S0001"))!.Name);
        await SubmitAsync("/StudentManagement/Delete/S0099");
        Assert.Null(Query(db => db.Students.Find("S0099")));
    }

    [Fact]
    public async Task Checks_students_and_courses()
    {
        Assert.Contains("already used", await SubmitAsync("/StudentManagement/Create", ("Student.Id", "S0001"), ("Student.Name", "Copy")));
        Assert.Contains("is required", await SubmitAsync("/StudentManagement/Create", ("Student.Id", "S5"), ("Student.Name", " ")));
        Assert.Contains("only letters and numbers", await SubmitAsync("/StudentManagement/Create", ("Student.Id", "a/b"), ("Student.Name", "Slash")));
        Assert.Contains("already used", await SubmitAsync("/CourseManagement/Create", ("Course.Code", "CST0001"), ("Course.Title", "Copy")));
        Assert.Contains("must be between", await SubmitAsync("/CourseManagement/Edit/CST0001", ("Course.Title", "Web"), ("Course.FeeBase", "10000")));
    }

    [Theory]
    [InlineData("/StudentManagement/Delete/S0001", "has 2 grades on file")]
    [InlineData("/CourseManagement/Delete/CST0005", "has 4 grades on file")]
    public async Task Refuses_to_delete_something_with_grades(string page, string message)
    {
        // The page has no delete button, so send the request with a token from another form
        Assert.DoesNotContain("btn-danger", await browser.GetStringAsync(page));
        Assert.Contains(message, await SubmitAsync(page, "/StudentManagement/Create", []));
        Assert.Equal(9, Query(db => db.AcademicRecords.Count()));
    }

    [Fact]
    public async Task Edits_a_course_and_keeps_its_records()
    {
        await SubmitAsync("/CourseManagement/Edit/CST0005", ("Course.Title", "New title"), ("Course.FeeBase", "12.50"));
        var course = Query(db => db.Courses.Include(c => c.AcademicRecords).Single(c => c.Code == "CST0005"));
        Assert.Equal(("New title", 12.5m, 4), (course.Title, course.FeeBase, course.AcademicRecords.Count));
    }

    [Fact]
    public async Task Shows_the_average_and_searches()
    {
        Assert.Contains(">80<", await browser.GetStringAsync("/StudentManagement/Details/S0001"));
        var found = await browser.GetStringAsync("/StudentManagement?Search=Robinson");
        Assert.Contains("Mary Robinson", found);
        Assert.DoesNotContain("Wei Gong", found);
    }

    [Theory]
    [InlineData("/StudentManagement/Edit/nobody")]
    [InlineData("/CourseManagement/Details/none")]
    [InlineData("/AcademicRecordManagement/Edit/S0001/none")]
    public async Task Shows_a_not_found_page(string page)
    {
        var response = await browser.GetAsync(page);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("does not exist", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Names_are_shown_as_text()
    {
        await SubmitAsync("/StudentManagement/Create", ("Student.Id", "X1"), ("Student.Name", "<script>bad()</script>"));
        Assert.DoesNotContain("<script>bad()", await browser.GetStringAsync("/StudentManagement"));
    }
}
