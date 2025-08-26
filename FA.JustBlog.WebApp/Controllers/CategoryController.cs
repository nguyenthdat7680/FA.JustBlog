using FA.JustBlog.Application.Dtos.CategoryDto;
using FA.JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api/Category";

        public CategoryController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        
    }
}
