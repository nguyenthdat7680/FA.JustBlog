using FA.JustBlog.Application.Dtos.CategoryDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Components.ViewComponents
{
    public class CategoryViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Category";

        public CategoryViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid? selectedCategoryId)
        {
            var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>(ApiUrl)
                              ?? new List<CategoryDto>();
            ViewBag.SelectedCategoryId = selectedCategoryId;
            return View("_CategoryDropdown", categories);
        }
        
    }
}
