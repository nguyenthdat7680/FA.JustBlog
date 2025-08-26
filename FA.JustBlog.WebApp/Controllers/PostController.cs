using System.Net.Http;
using FA.JustBlog.Application.Dtos.BaseDto;
using FA.JustBlog.Application.Dtos.CategoryDto;
using FA.JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class PostController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Post";

        public PostController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        
        // Lấy danh sách bài viết được xem nhiều nhất
        public async Task<IActionResult> MostViewedPosts(int count = 5)
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}/most-viewed/{count}");
            return PartialView("_ListPosts", posts);
        }

        // Lấy danh sách bài viết mới nhất
        public async Task<IActionResult> LatestPosts()
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>("https://localhost:7213/api/Post/latest/5");
            return PartialView("_ListPosts", posts);
        }


        public async Task<IActionResult> Index()
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}") ?? new List<PostDto>();
            return View(posts);
        }

        public async Task<IActionResult> LoadPostsByCategory(Guid? categoryId, int page = 1, int pageSize = 3)
        {
            PageResultDto<PostDto> pagedPosts;

            if (categoryId == null)
            {
                pagedPosts = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>($"{ApiUrl}/post_paged?page={page}&pageSize={pageSize}");
            }
            else
            {
                pagedPosts = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>($"{ApiUrl}/by-category/{categoryId}?page={page}&pageSize={pageSize}");
            }

            return PartialView("~/Views/Shared/Components/Posts/_PostListPartial.cshtml", pagedPosts);
        }
        //public async Task<IActionResult> LoadPostsByCategory(Guid? categoryId, string search = "", int page = 1, int pageSize = 3)
        //{
        //    PageResultDto<PostDto> pagedPosts;

        //    // Gọi API để lấy danh sách bài viết theo danh mục (hoặc tất cả nếu không có danh mục)
        //    if (categoryId == null)
        //    {
        //        pagedPosts = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>($"{ApiUrl}/post_paged?page={page}&pageSize={pageSize}");
        //    }
        //    else
        //    {
        //        pagedPosts = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>($"{ApiUrl}/by-category/{categoryId}?page={page}&pageSize={pageSize}");
        //    }

        //    // Nếu có từ khóa tìm kiếm, thực hiện lọc trên MVC
        //    if (!string.IsNullOrEmpty(search))
        //    {
        //        pagedPosts.Items = pagedPosts.Items
        //            .Where(p => p.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        //                        p.Content.Contains(search, StringComparison.OrdinalIgnoreCase))
        //            .ToList();
        //    }

        //    return PartialView("~/Views/Shared/Components/Posts/_PostListPartial.cshtml", pagedPosts);
        //}



        public async Task<IActionResult> Details(Guid id)
        {
            var post = await _httpClient.GetFromJsonAsync<PostDto>($"{ApiUrl}/{id}");
            post.ViewCount++;
            post.AuthorName = "Admin";
            
            if (post == null)
            {
                return NotFound("Bài viết không tồn tại.");
            }

            ViewData["Title"] = post.Title; 
            ViewData["HeaderImage"] = "/TempBlog/assets/img/post-bg.jpg";
            var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{post.Id}", post);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"❌ Lỗi API khi cập nhật ViewCount: {response.StatusCode}, Nội dung lỗi: {errorContent}");
            }

            return View(post);
        }
        
        public IActionResult Create()
        {
            ViewData["Title"] = "Create";
            ViewData["HeaderImage"] = "/TempBlog/assets/img/home-bg.jpg";
            return View();
        }

        // Xử lý thêm bài viết
        [HttpPost]
        public async Task<IActionResult> Create(PostDto postDto)
        {
            var userId = HttpContext.Session.GetString("userId");

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                ViewBag.Error = "Không xác định được UserId!";
                return View(postDto);
            }

            postDto.UserId = userGuid;

            var response = await _httpClient.PostAsJsonAsync($"{ApiUrl}/them-moi", postDto);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Không thể thêm bài viết. Vui lòng thử lại!";
            return View(postDto);
        }


    }
}
