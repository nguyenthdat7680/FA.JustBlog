using FA.JustBlog.Application.Dtos.UserDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/User";

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // Hiển thị form đăng ký
        public IActionResult Register()
        {
            ViewData["HeaderImage"] = "/TempBlog/assets/img/post-sample-image.jpg";
            return View();
        }

        // Xử lý đăng ký tài khoản
        [HttpPost]
        public async Task<IActionResult> Register(UserCreateDto userDto)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiUrl, userDto);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Success = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Error = "Đăng ký thất bại. Vui lòng thử lại!";
            return View();
        }
    }
}
