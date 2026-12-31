In Visual Studio:
 Go to Tools → NuGet Package Manager → Package Manager Console.

```cmd
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
```

```cmd
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -Version 8.0.0
```

```cmd
dotnet --version
```


## Project Structure

```text
IdentityDemo
│
├── Controllers
│   ├── HomeController.cs
│   └── AccountController.cs #
│
├── Models
│   └── JonashDb.cs #
│
├── Views
│   ├── Home
│   │   ├── Index.cshtml #
│   │   └── Privacy.cshtml
│   │
│   ├── Account
│   │   └── Login.cshtml #
│   │
│   └── Shared
│
├── wwwroot
│
├── Program.cs #
├── appsettings.json
└── IdentityDemo.csproj
```

### Test authentication and authorization
Try these operations in order:
1. Register the first user
   
   Example:
   - Email: jonash@gmail.com
   - Password: Jonash@123
   Admin role
   The first registered user becomes Admin.
2. Access Profile
   
   Open /Account/Profile.
   
   Expected: Welcome jonash@gmail.com
3. Access Admin
   
   Open /Account/Admin.
   
   Expected: Admin page
4. Register another user
   
   The second user automatically receives the User role.
5. Test authorization
   
   Log in as the second user and try /Account/Admin.
   
   The second user should not have permission to access the Admin page.

Important: Your lecture's first-user Admin logic assumes a fresh database. If you already have users in JonashLoginDB, the next registration will get the User role. Also, configure the Identity cookie's access-denied path if you want unauthorized users redirected to your AccessDenied action.


Open your browser and navigate to:
```link
https://localhost:YOUR_PORT/Account/Login
```

Important
- AddDbContext<JonashDb>() registers your database context.
- AddIdentity<IdentityUser, IdentityRole>() registers the user and role types.
- AddEntityFrameworkStores<JonashDb>() tells Identity to store users and roles in SQL Server.
- EnsureCreated() creates the database and its tables if they don't exist.
- UseAuthentication() identifies logged-in users.
- UseAuthorization() checks whether users have permission to access a page.