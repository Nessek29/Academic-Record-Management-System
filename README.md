# Academic Record Management System

A web app for keeping students, courses and grades, built with ASP.NET Core Razor Pages, Entity Framework Core and SQL Server.

![The list of students with their averages](docs/students.png)

| Home | A student's grades |
| --- | --- |
| ![The home page](docs/home.png) | ![Grades and average for one student](docs/student.png) |

## Features

- Add, edit, search and delete students and courses
- Record a grade for a student in a course, or leave it ungraded until later
- See each student's average and everyone's grades in a course
- Clear messages when something can't be saved or deleted

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Docker](https://www.docker.com/products/docker-desktop/).

1. Choose a password for your local database. SQL Server wants at least 8 characters, with upper case, lower case, a number and a symbol.

   ```bash
   export MSSQL_SA_PASSWORD='choose-your-Own-1'
   ```

2. Start SQL Server. The first start takes about half a minute.

   ```bash
   docker compose up -d
   ```

3. Tell the app how to connect. This is saved outside the repository.

   ```bash
   dotnet user-secrets set ConnectionStrings:StudentRecord "Server=127.0.0.1,1433;Database=StudentRecord;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=true" --project AcademicRecords.csproj
   ```

4. Start the app, then open <http://localhost:5210>.

   ```bash
   dotnet run --project AcademicRecords.csproj
   ```

The first run creates the database and fills it with sample data.

## Test it

The tests start the real app and use its pages with an in-memory database, so they don't need Docker.

```bash
dotnet test AcademicRecords.sln
```

## How it is built

| Folder | Job |
| --- | --- |
| `DataAccess/` | The three tables, their rules, and the sample data |
| `Pages/` | One folder of pages each for students, courses and records |
| `tests/` | Tests that use the pages like a browser |

- **A record is identified by a student and a course together**, so every link and query uses both.
- **Grades are never deleted by accident.** A student or course with grades can't be deleted until the grades are.
- **The rules sit on the tables' classes**, so the browser and the server check the same things.
- **No password is stored in the code.** The connection string comes from user secrets or an environment variable.

This is a learning project. It has no login, so it is not ready for real student data.
