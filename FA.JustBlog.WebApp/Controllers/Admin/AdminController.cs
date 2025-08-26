using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers.Admin
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            string token = HttpContext.Session.GetString("jwt");
            string role = HttpContext.Session.GetString("userRole");

            if (string.IsNullOrEmpty(token) || role != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }
    }
}
