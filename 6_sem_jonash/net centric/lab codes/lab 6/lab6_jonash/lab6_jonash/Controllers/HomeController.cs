
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace StateApp.Controllers
{
    public class HomeController(IMemoryCache jonashCache) : Controller
    {
        public IActionResult Index() => View();

        // 1. Query String
        public IActionResult Welcome(string name)
            => Content("Welcome " + name);

        // 2. Hidden Field
        [HttpPost]
        public IActionResult Hidden(int id)
            => Content("Hidden Id: " + id);

        // 3. Cookie
        public IActionResult SaveCookie(string name)
        {
            Response.Cookies.Append("jonashUser", name);
            return RedirectToAction("ReadCookie");
        }

        public IActionResult ReadCookie()
            => Content("Cookie: " + Request.Cookies["jonashUser"]);

        // 4. Session
        public IActionResult Login(string name)
        {
            HttpContext.Session.SetString("jonashLogin", name);
            return RedirectToAction("Profile");
        }

        public IActionResult Profile()
            => Content("Profile: " +
                HttpContext.Session.GetString("jonashLogin"));

        // 5. TempData
        public IActionResult SaveStudent()
        {
            TempData["msg"] = "Student Saved";
            return RedirectToAction("Index");
        }

        // 6. HttpContext
        public IActionResult Browser()
            => Content(HttpContext.Request.Headers["User-Agent"].ToString());

        // 7. Cache
        public IActionResult Cache()
            => Content(jonashCache.GetOrCreate(
                "jonashTime",
                e => DateTime.Now.ToString())!);
    }
}
