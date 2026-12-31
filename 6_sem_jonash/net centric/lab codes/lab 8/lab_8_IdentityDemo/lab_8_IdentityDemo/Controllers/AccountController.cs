
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[AutoValidateAntiforgeryToken]
public class AccountController(
    UserManager<IdentityUser> jonashUsers,
    RoleManager<IdentityRole> jonashRoles,
    SignInManager<IdentityUser> jonashSignIn
) : Controller
{
    public IActionResult Login() => View();

    // Register user
    [HttpPost]
    public async Task<IActionResult> Register(string email, string password)
    {
        // First user becomes Admin, others become User
        var role = jonashUsers.Users.Any() ? "User" : "Admin";

        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        var result = await jonashUsers.CreateAsync(user, password);

        if (result.Succeeded)
        {
            if (!await jonashRoles.RoleExistsAsync(role))
            {
                await jonashRoles.CreateAsync(new IdentityRole(role));
            }

            await jonashUsers.AddToRoleAsync(user, role);
        }

        return Content("Register: " +
            (result.Succeeded ? "Success" :
            string.Join(", ", result.Errors.Select(e => e.Description))));
    }

    // Login user
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var result = await jonashSignIn.PasswordSignInAsync(
            email, password, false, true);

        return Content("Login: " + result);
    }

    // Logout user
    public async Task<IActionResult> Logout()
    {
        await jonashSignIn.SignOutAsync();

        return RedirectToAction("Login");
    }

    // Only logged-in users
    [Authorize]
    public IActionResult Profile()
    {
        return Content("Welcome " + User.Identity!.Name);
    }

    // Only Admin
    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        return Content("Admin page");
    }

    public IActionResult AccessDenied()
    {
        return Content("Access Denied");
    }
}
