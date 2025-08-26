using FA.JustBlog.Application.Dtos.BaseDto;
using FA.JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Components.ViewComponents
{
    public class PostListViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Post/paged";

        public PostListViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync(int page = 1, int pageSize = 3)
        {
            var urlWithParams = $"{ApiUrl}?page={page}&pageSize={pageSize}";
            var postPage = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>(urlWithParams);

            return View("/Views/Shared/Components/Posts/_PostListPartial.cshtml", postPage);
        }


    }
}
