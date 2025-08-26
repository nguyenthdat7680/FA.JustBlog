using FA.JustBlog.Domain.Entity;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using FA.JustBlog.Application.Dtos.CategoryDto;

namespace FA.JustBlog.WebApp.Controllers.Admin
{
    public class AdminCategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Category";

        public AdminCategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // Hiển thị danh sách danh mục
        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>(ApiUrl);
                return View(categories);
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = "Lỗi khi lấy danh mục: " + ex.Message;
                return View(new List<CategoryDto>());
            }
        }

        // Trang thêm danh mục
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto categoryDto)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsJsonAsync(ApiUrl, categoryDto);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Không thể thêm danh mục.";
            return View(categoryDto);
        }

        // Hiển thị trang chỉnh sửa danh mục
        public async Task<IActionResult> Edit(Guid id)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var categoryDto = await _httpClient.GetFromJsonAsync<CategoryDto>($"{ApiUrl}/{id}");

            if (categoryDto == null)
            {
                return NotFound();
            }

            return View(categoryDto);
        }

        // Xử lý cập nhật danh mục
        [HttpPost]
        public async Task<IActionResult> Update(Guid id, CategoryDto categoryDto)
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", categoryDto);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Không thể cập nhật danh mục.";
            return View("Edit", categoryDto);
        }

        // Xóa danh mục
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

            ViewBag.Error = "Không thể xóa danh mục.";
            return RedirectToAction("Index");
        }
    }
}
