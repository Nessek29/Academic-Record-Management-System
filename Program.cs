using AcademicRecords.DataAccess;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<StudentRecordContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("StudentRecord")
            ?? throw new InvalidOperationException("Set ConnectionStrings:StudentRecord. See the README."),
        sql => sql.EnableRetryOnFailure()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // First run: make the database and fill it with sample data
    using var scope = app.Services.CreateScope();
    await SampleData.CreateAsync(scope.ServiceProvider.GetRequiredService<StudentRecordContext>());
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error", "?status={0}");
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
