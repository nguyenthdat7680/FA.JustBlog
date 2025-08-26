using System.Diagnostics;
using FA.JustBlog.Application.Dtos.CategoryDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.WebApp.Components.ViewComponents;
using FA.JustBlog.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7213/api";

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Home";
            ViewData["HeaderImage"] = "/TempBlog/assets/img/home-bg.jpg";
            return View();
        }

        public IActionResult Details(Guid id)
        {
            ViewData["Title"] = "Login";
            ViewData["HeaderImage"] = "/TempBlog/assets/img/home-bg.jpg";
            return View(id); 
        }
        public IActionResult About()
        {
            ViewData["Title"] = "Login";
            ViewData["HeaderImage"] = "/TempBlog/assets/img/about-bg.jpg";
            return View();
        }


    }
}
