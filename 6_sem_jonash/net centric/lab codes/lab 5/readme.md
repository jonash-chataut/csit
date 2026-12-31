```
Install-Package Microsoft.EntityFrameworkCore.Sqlite -Version 8.0.0
```


```text
JonashHRSystem
│
├── Dependencies
│
├── Program.cs
│
├── JonashHRSystem.csproj
│
└── JonashHRDatabase.db  (created when the program runs)
```

---


# HR Management System using ASP.NET Core MVC, Entity Framework Core and SQLite

## 1. Introduction

This practical demonstrates how to create an HR Management System using:

- ASP.NET Core MVC
- Entity Framework Core
- SQLite Database
- C#

The system allows employees to submit leave requests and HR to view, update, approve, and delete leave records.

### CRUD Operations

| Operation | Description |
|---|---|
| Create | Add employees and submit leave requests |
| Read | Display employee leave reports |
| Update | Edit or approve leave requests |
| Delete | Delete cancelled leave requests |

---

## 2. Requirements

- Visual Studio 2022
- .NET SDK
- ASP.NET Core MVC project template
- Entity Framework Core
- SQLite

Check the installed SDK:

```powershell
dotnet --version
```

The SDK version and project target framework are different. Check the target framework in the `.csproj` file.

---

## 3. Create an MVC Project

1. Open Visual Studio 2022.
2. Select **Create a new project**.
3. Search for `ASP.NET Core Web App (Model-View-Controller)`.
4. Select the template.
5. Click **Next**.
6. Enter the project name:

```text
JonashHRSystem
```

7. Select your project location.
8. Choose the appropriate installed .NET framework.
9. Click **Create**.

---

## 4. Install Entity Framework Core SQLite Package

Open:

**Tools → NuGet Package Manager → Package Manager Console**

If your project targets `net9.0`, execute:

```powershell
Install-Package Microsoft.EntityFrameworkCore.Sqlite -Version 9.0.0
```

If your project targets `net8.0`, execute:

```powershell
Install-Package Microsoft.EntityFrameworkCore.Sqlite -Version 8.0.0
```

The package's major version should match your project's target framework.

---

## 5. Project Structure

```text
JonashHRSystem
│
├── Controllers
│   ├── HomeController.cs
│   └── LeaveController.cs
│
├── Data
│   └── JonashHRContext.cs
│
├── Models
│   ├── Employee.cs
│   └── Leave.cs
│
├── Views
│   ├── Home
│   │   └── Index.cshtml
│   │
│   ├── Leave
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   │
│   └── Shared
│
├── wwwroot
│
├── Program.cs
├── appsettings.json
└── JonashHRSystem.csproj
```

---

## 6. Create Model Classes

Models represent the database tables.

### Models/Employee.cs

Create a class named `Employee.cs` inside the Models folder.

```csharp
namespace JonashHRSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
```

### Models/Leave.cs

Create another class named `Leave.cs`.

```csharp
namespace JonashHRSystem.Models
{
    public class Leave
    {
        public int Id { get; set; }

        public string Employee { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public int Days { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
```

**Explanation:**

- `Id`: Primary key of the table.
- `Employee`: Name of the employee requesting leave.
- `Reason`: Reason for requesting leave.
- `Days`: Number of leave days.
- `Status`: Current leave status, initially Pending.

---

## 7. Create Database Context

Create a folder named `Data`.

Inside it, create `JonashHRContext.cs`.

```csharp
using Microsoft.EntityFrameworkCore;
using JonashHRSystem.Models;

namespace JonashHRSystem.Data
{
    public class JonashHRContext : DbContext
    {
        public JonashHRContext(
            DbContextOptions<JonashHRContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Leave> Leaves { get; set; }
    }
}
```

**Explanation:**

- `DbContext`: Base class provided by Entity Framework Core.
- `DbSet<Employee>`: Represents the Employee database table.
- `DbSet<Leave>`: Represents the Leave database table.
- `DbContextOptions`: Receives database configuration.

---

## 8. Configure Program.cs

Open `Program.cs` and configure the database connection.

```csharp
using Microsoft.EntityFrameworkCore;
using JonashHRSystem.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<JonashHRContext>(options =>
    options.UseSqlite("Data Source=JonashHRDatabase.db"));

var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Explanation:**

- `AddControllersWithViews()`: Registers MVC services.
- `AddDbContext()`: Registers the database context.
- `UseSqlite()`: Configures SQLite as the database.
- `UseStaticFiles()`: Allows CSS, JavaScript and image files.
- `UseRouting()`: Enables routing.
- `UseAuthorization()`: Enables authorization middleware.
- `MapControllerRoute()`: Configures the default MVC route.

The SQLite database file will be created when the database is initialized.

---

## 9. Create LeaveController

Create `LeaveController.cs` inside the Controllers folder.

This controller handles all CRUD operations.

```csharp
using Microsoft.AspNetCore.Mvc;
using JonashHRSystem.Data;
using JonashHRSystem.Models;

namespace JonashHRSystem.Controllers
{
    public class LeaveController : Controller
    {
        private readonly JonashHRContext _context;

        public LeaveController(JonashHRContext context)
        {
            _context = context;
        }

        // READ
        public IActionResult Index()
        {
            var leaves = _context.Leaves.ToList();

            return View(leaves);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Create(Leave leave)
        {
            _context.Leaves.Add(leave);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE - GET
        public IActionResult Edit(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave == null)
                return NotFound();

            return View(leave);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(Leave leave)
        {
            _context.Leaves.Update(leave);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE - GET
        public IActionResult Delete(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave == null)
                return NotFound();

            return View(leave);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var leave = _context.Leaves.Find(id);

            if (leave != null)
            {
                _context.Leaves.Remove(leave);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
```

### Important Controller Methods

| Method | Purpose |
|---|---|
| `Add()` | Adds a new record |
| `ToList()` | Retrieves all records |
| `Find(id)` | Finds a record using its primary key |
| `Update()` | Marks a record for updating |
| `Remove()` | Marks a record for deletion |
| `SaveChanges()` | Saves database changes |
| `RedirectToAction()` | Redirects to another controller action |
| `View()` | Returns a Razor View |

---

## 10. Create Views

Create a folder named `Leave` inside the Views folder.

### 10.1 Index.cshtml (Read)

This page displays all leave requests.

**Views/Leave/Index.cshtml**

```cshtml
@model List<JonashHRSystem.Models.Leave>

<h2>Jonash HR Leave Report</h2>

<a asp-action="Create" class="btn btn-primary">
    Apply for Leave
</a>

<table class="table">
    <thead>
        <tr>
            <th>Employee</th>
            <th>Reason</th>
            <th>Days</th>
            <th>Status</th>
            <th>Actions</th>
        </tr>
    </thead>

    <tbody>
        @foreach (var leave in Model)
        {
            <tr>
                <td>@leave.Employee</td>
                <td>@leave.Reason</td>
                <td>@leave.Days</td>
                <td>@leave.Status</td>

                <td>
                    <a asp-action="Edit"
                       asp-route-id="@leave.Id">Edit</a>

                    <a asp-action="Delete"
                       asp-route-id="@leave.Id">Delete</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

### 10.2 Create.cshtml (Create)

This page allows employees to submit leave requests.

**Views/Leave/Create.cshtml**

```cshtml
@model JonashHRSystem.Models.Leave

<h2>Apply for Leave</h2>

<form asp-action="Create" method="post">

    <label>Employee Name</label>
    <input asp-for="Employee" class="form-control" />

    <br />

    <label>Reason</label>
    <input asp-for="Reason" class="form-control" />

    <br />

    <label>Number of Days</label>
    <input asp-for="Days" type="number" class="form-control" />

    <br />

    <button type="submit" class="btn btn-primary">
        Submit Request
    </button>

</form>
```

### 10.3 Edit.cshtml (Update)

This page allows HR to update a leave request.

**Views/Leave/Edit.cshtml**

```cshtml
@model JonashHRSystem.Models.Leave

<h2>Update Leave Request</h2>

<form asp-action="Edit" method="post">

    <input type="hidden" asp-for="Id" />

    <label>Employee Name</label>
    <input asp-for="Employee" class="form-control" />

    <br />

    <label>Reason</label>
    <input asp-for="Reason" class="form-control" />

    <br />

    <label>Number of Days</label>
    <input asp-for="Days" type="number" class="form-control" />

    <br />

    <label>Status</label>
    <select asp-for="Status" class="form-control">
        <option>Pending</option>
        <option>Approved</option>
        <option>Rejected</option>
    </select>

    <br />

    <button type="submit" class="btn btn-success">
        Update
    </button>

</form>
```

### 10.4 Delete.cshtml (Delete)

This page confirms deletion of a leave request.

**Views/Leave/Delete.cshtml**

```cshtml
@model JonashHRSystem.Models.Leave

<h2>Delete Leave Request</h2>

<p>Are you sure you want to delete this request?</p>

<p>Employee: @Model.Employee</p>

<p>Reason: @Model.Reason</p>

<form asp-action="Delete" method="post">

    <input type="hidden" asp-for="Id" />

    <button type="submit" class="btn btn-danger">
        Confirm Delete
    </button>

    <a asp-action="Index" class="btn btn-secondary">
        Cancel
    </a>

</form>
```

---

## 11. Initialize the Database

For a simple classroom setup, you can initialize the database automatically.

Add the following code in `Program.cs`, after `var app = builder.Build();` and before middleware configuration:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<JonashHRContext>();

    db.Database.EnsureCreated();
}
```

`EnsureCreated()` creates the database and its tables if they do not already exist.

**Note:** `EnsureCreated()` is suitable for a simple demonstration. For larger applications, use EF Core migrations.

---

## 12. Add a Button to the Homepage

The default MVC homepage displays the Welcome page.

To navigate to the leave report from the homepage, open:

`Views/Home/Index.cshtml`

Add:

```cshtml
<div class="text-center mt-4">
    <a asp-controller="Leave"
       asp-action="Index"
       class="btn btn-primary">
        HR Leave Management
    </a>
</div>
```

Now you can open the leave management system by clicking the button.

---

## 13. Run the Application

1. Save all files using `Ctrl + S`.
2. Right-click the project in Solution Explorer.
3. Select **Set as Startup Project**.
4. Select **Build → Build Solution**.
5. If there are no errors, press `F5` or `Ctrl + F5`.
6. Open the homepage.
7. Click the **HR Leave Management** button.

You can also navigate directly to:

```text
https://localhost:YOUR_PORT/Leave
```

Replace `YOUR_PORT` with the port displayed in your browser.

---

## 14. Test CRUD Operations

| Operation | How to test |
|---|---|
| Create | Click Apply for Leave and submit the form |
| Read | Open the HR Leave Report |
| Update | Click Edit and change the leave status to Approved |
| Delete | Click Delete and confirm deletion |

### Expected Application Behavior

1. Homepage displays the HR Leave Management button.
2. Clicking the button opens the leave report.
3. Employees can submit leave requests.
4. HR can view all leave requests.
5. HR can edit leave information and approve or reject requests.
6. HR can delete cancelled requests.

---

## 15. Console Application vs MVC Application

| Console Application | MVC Application |
|---|---|
| `Console.WriteLine()` | HTML/Razor View |
| `Console.ReadLine()` | HTML form |
| `Main()` | `Program.cs` configures the web app |
| Database operations in Main | Database operations in Controller |
| Console output | Browser output |
| User enters data in console | User enters data through web forms |

In the console application, the program automatically inserts sample employees, approves a leave request and deletes another request.

In MVC, these operations are performed through web forms and buttons.

---

## 16. Common Errors

### Error 1: Entity Framework Core namespace not found

Check whether the SQLite package is installed and compatible with the target framework.

### Error 2: Database connection error

Check the SQLite connection string:

```csharp
options.UseSqlite("Data Source=JonashHRDatabase.db");
```

### Error 3: View not found

Make sure the folder and file names match:

```text
Views/Leave/Index.cshtml
Views/Leave/Create.cshtml
Views/Leave/Edit.cshtml
Views/Leave/Delete.cshtml
```

### Error 4: Changes are not saved

Make sure you call:

```csharp
_context.SaveChanges();
```

after database modifications.

### Error 5: Controller cannot access database

Check that `AddDbContext<JonashHRContext>()` is registered in `Program.cs` and that the context is injected into the controller.

---

## 17. Important Concepts to Remember

- **Model:** Represents the data and database entities.
- **View:** Displays the user interface.
- **Controller:** Handles user requests and performs operations.
- **DbContext:** Manages database communication.
- **DbSet:** Represents a database table.
- **Dependency Injection:** Provides the database context to the controller.
- **SaveChanges():** Saves changes to the database.
- **Razor:** Allows C# code to be used inside HTML views.

---

## 18. GitHub Checklist

Before uploading the project to GitHub:

- Include the Models, Views, Controllers and Data folders.
- Include `Program.cs` and the `.csproj` file.
- Include this Markdown documentation.
- Do not upload `bin/`, `obj/` or `.vs/`.
- Do not upload passwords or sensitive configuration.
- Include screenshots of the running application if required.

**Documentation file name:**

```text
HR-Management-System-MVC.md
```
