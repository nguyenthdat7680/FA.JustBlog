using FA.JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Components.ViewComponents
{
    public class MostViewedPostsViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Post";

        public MostViewedPostsViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 5)
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}/most-viewed/{count}");
            return View("/Views/Shared/Components/Posts/_ListPosts.cshtml", posts);
        }
    }
}
