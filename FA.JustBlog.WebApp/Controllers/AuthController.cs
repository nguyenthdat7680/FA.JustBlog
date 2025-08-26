using FA.JustBlog.WebApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace FA.JustBlog.WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiUrl = "https://localhost:7213/api/auth/login";

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewData["Title"] = "Login";
            ViewData["HeaderImage"] = "/TempBlog/assets/img/about-bg.jpg";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Tên đăng nhập và mật khẩu không được để trống!";
                return View();
            }

            var requestBody = new { UserName = username, Password = password };
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync(ApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }

            var responseData = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
            string token = responseData?.token;

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Không nhận được Token!";
                return View();
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            string role = jwtToken.Claims.FirstOrDefault(c => c.Type == "role")?.Value ?? "User";
            bool status = bool.TryParse(jwtToken.Claims.FirstOrDefault(c => c.Type == "Status")?.Value, out bool isActive) && isActive;
            string userId = jwtToken.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;

            if (status) 
            {
                ViewBag.Error = "Tài khoản của bạn chưa được kích hoạt!";
                return View();
            }

            HttpContext.Session.SetString("jwt", token);
            HttpContext.Session.SetString("userRole", role);
            HttpContext.Session.SetString("userId", userId);

            return role == "Admin" ? RedirectToAction("Dashboard", "Admin") : RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            HttpContext.Session.Remove("jwt");
            HttpContext.Session.Remove("userRole");
            return RedirectToAction("Login");
        }
    }
}
