using FA.JustBlog.Application.Dtos.CommentDto;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers.Admin
{
    public class AdminCommentController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/comments";

        public AdminCommentController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IActionResult> Index(string search = "")
        {
            var token = HttpContext.Session.GetString("jwt");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            List<CommentDto>? comments = new List<CommentDto>();
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<CommentDto>>(ApiUrl);
                if (!string.IsNullOrEmpty(search))
                {
                    comments = response?.Where(c => c.Content.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                else
                {
                    comments = response;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi khi tải danh sách bình luận: " + ex.Message;
            }

            return View(comments);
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

            ViewBag.Error = "Xóa bình luận thất bại.";
            return RedirectToAction("Index");
        }
    }
}

