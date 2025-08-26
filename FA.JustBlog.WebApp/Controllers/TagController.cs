using FA.JustBlog.Application.Dtos.TagDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class TagController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Tag";

        public TagController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }
        public async Task<IActionResult> PopularTags()
        {
            Console.WriteLine("PopularTags() được gọi!");
            List<TagDto> tags = new List<TagDto>();

            try
            {
                var response = await _httpClient.GetAsync($"{ApiUrl}/top10");

                if (response.IsSuccessStatusCode)
                {
                    tags = await response.Content.ReadFromJsonAsync<List<TagDto>>() ?? new List<TagDto>();
                }
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
            }

            return PartialView("~/Views/Tag/_PopularTags.cshtml", tags);
        }




    }
}
