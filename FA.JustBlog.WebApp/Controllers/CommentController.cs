using System.Net.Http;
using FA.JustBlog.Application.Dtos.CommentDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class CommentController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/comments";

        public CommentController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> CommentsByPost(Guid postId)
        {
            var comments = await _httpClient.GetFromJsonAsync<IEnumerable<CommentDto>>($"{ApiUrl}/post/{postId}");
            return PartialView("_CommentList", comments);
        }

        // Hiển thị form thêm bình luận
        public IActionResult Create(Guid postId)
        {
            var comment = new CommentCreateDto { PostId = postId };
            return PartialView("_CreateComment", comment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CommentCreateDto comment)
        {
            if (!ModelState.IsValid)
            {
                // Nếu không hợp lệ, trả về lại view Details
                return RedirectToAction("Details", "Post", new { postId = comment.PostId });
            }
            var userId = HttpContext.Session.GetString("userId");

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                ViewBag.Error = "Không xác định được UserId!";
                return View(comment);
            }

            comment.UserId = userGuid;

            var response = await _httpClient.PostAsJsonAsync(ApiUrl, comment);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Details", "Post", new { id = comment.PostId });
            }

            // Nếu có lỗi khi gửi bình luận
            ModelState.AddModelError("", "Có lỗi xảy ra khi thêm bình luận.");
            return RedirectToAction("Details", "Post", new { postId = comment.PostId });
        }
    }
}
