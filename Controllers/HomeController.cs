using Microsoft.AspNetCore.Mvc;
using TP1_2_3_4.Services;

namespace TP1_2_3_4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMovieService _movieService;

        public HomeController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return View(movies);
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Application de gestion de films avec ASP.NET Core MVC";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Page de contact";
            return View();
        }
    }
}
