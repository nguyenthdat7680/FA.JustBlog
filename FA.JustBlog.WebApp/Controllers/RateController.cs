using FA.JustBlog.Application.Dtos.RateDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class RatingController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Rate";

        public RatingController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost]
        public async Task<IActionResult> RatePost(Guid postId, int rating)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiUrl, new RateDto { PostId = postId, Score = rating });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<dynamic>();
                return Json(new { success = true, averageRating = result?.averageRating });
            }

            return Json(new { success = false });
        }
    }
}
