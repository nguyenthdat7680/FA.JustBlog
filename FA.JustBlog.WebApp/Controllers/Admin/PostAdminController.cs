using System.Text;
using System.Text.Json;
using FA.JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FA.JustBlog.WebApp.Controllers.Admin
{
    public class PostAdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Post";

        public PostAdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // 📌 Lấy danh sách bài viết
        public async Task<IActionResult> Index()
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}") ?? new List<PostDto>();
            return View(posts);
        }

        // 📌 Xem chi tiết bài viết
        public async Task<IActionResult> Details(Guid id)
        {
            var post = await _httpClient.GetFromJsonAsync<PostDto>($"{ApiUrl}/{id}");
            if (post == null) return NotFound("Bài viết không tồn tại.");
            return View(post);
        }

        // 📌 Hiển thị form tạo bài viết
        public IActionResult Create()
        {
            return View();
        }

        // 📌 Xử lý tạo bài viết mới
        [HttpPost]
        public async Task<IActionResult> Create(PostDto post)
        {
            if (!ModelState.IsValid) return View(post);
            var response = await _httpClient.PostAsJsonAsync(ApiUrl, post);
            if (response.IsSuccessStatusCode) return RedirectToAction("Index");
            return View(post);
        }


        [HttpGet]
        public async Task<IActionResult> FilterPosts(bool? status)
        {
            List<PostDto> posts;
            if (status.HasValue)
            {
                posts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}/filter-status?isPublished={status.Value}");
            }
            else
            {
                posts = await _httpClient.GetFromJsonAsync<List<PostDto>>(ApiUrl) ?? new List<PostDto>();
            }

            return Json(posts);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var post = await _httpClient.GetFromJsonAsync<PostDto>($"{ApiUrl}/{id}");
            if (post == null)
            {
                return NotFound("Bài viết không tồn tại.");
            }

            return View(post);
        }

        // Cập nhật bài viết
        [HttpPost]
        public async Task<IActionResult> Edit(PostDto model)
        {
            if (model == null)
            {
                return BadRequest("Dữ liệu bài viết không hợp lệ.");
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            

            var response = await _httpClient.PutAsync($"{ApiUrl}/{model.Id}", content);


            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Cập nhật thất bại! Mã lỗi: {response.StatusCode}, Nội dung lỗi: {errorMessage}");
                ModelState.AddModelError("", $"Cập nhật thất bại: {errorMessage}");
                return View(model);
            }

            return RedirectToAction("Index");
        }


        // Xóa bài viết
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}/soft-delete");

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest("Xóa thất bại.");
            }

            return Ok();
        }


    }
}
