using System.Net.Http.Headers;
using FA.JustBlog.Application.Dtos.UserDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers.Admin
{
    public class AdminUserController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/User";

        public AdminUserController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("jwt"); // Lấy token từ session
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth"); // Nếu chưa đăng nhập, chuyển về trang Login
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var users = await _httpClient.GetFromJsonAsync<List<UserDto>>(ApiUrl);
                return View(users);
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = "Lỗi khi lấy dữ liệu người dùng: " + ex.Message;
                return View(new List<UserDto>());
            }
        }
        
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return BadRequest(); 
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(Guid id)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


            var response = await _httpClient.PutAsync($"{ApiUrl}/{id}/status", null);


            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ErrorMessage = "Không thể cập nhật trạng thái.";
                return RedirectToAction("Index"); 
            }
        }


    }
}
