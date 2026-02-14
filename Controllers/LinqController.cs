using Microsoft.AspNetCore.Mvc;
using TP1_2_3_4.Services;

namespace TP1_2_3_4.Controllers
{
    public class LinqController : Controller
    {
        private readonly ILinqService _linqService;

        public LinqController(ILinqService linqService)
        {
            _linqService = linqService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> OrderedByName()
        {
            var movies = await _linqService.GetMoviesOrderedByNameAsync();
            ViewBag.Title = "Films triés par nom";
            return View("MovieList", movies);
        }

        public async Task<IActionResult> OrderedByPriceDesc()
        {
            var movies = await _linqService.GetMoviesOrderedByPriceDescAsync();
            ViewBag.Title = "Films triés par prix (décroissant)";
            return View("MovieList", movies);
        }

        public async Task<IActionResult> ByGenre(string genre = "Action")
        {
            var movies = await _linqService.GetMoviesByGenreAsync(genre);
            ViewBag.Title = $"Films du genre {genre}";
            return View("MovieList", movies);
        }

        public async Task<IActionResult> ReleasedAfter()
        {
            var date = new DateTime(2000, 1, 1);
            var movies = await _linqService.GetMoviesReleasedAfterAsync(date);
            ViewBag.Title = $"Films sortis après {date:yyyy}";
            return View("MovieList", movies);
        }

        public async Task<IActionResult> Top5Expensive()
        {
            var movies = await _linqService.GetTop5MostExpensiveMoviesAsync();
            ViewBag.Title = "Top 5 des films les plus chers";
            return View("MovieList", movies);
        }

        public async Task<IActionResult> CountByGenre()
        {
            var counts = await _linqService.GetMovieCountByGenreAsync();
            return View(counts);
        }

        public async Task<IActionResult> AveragePrice()
        {
            var average = await _linqService.GetAveragePriceAsync();
            ViewBag.AveragePrice = average;
            return View();
        }

        public async Task<IActionResult> NamesAndPrices()
        {
            var data = await _linqService.GetMovieNamesAndPricesAsync();
            return View(data);
        }

        public async Task<IActionResult> GroupedByGenre()
        {
            var groups = await _linqService.GetMoviesGroupedByGenreAsync();
            return View(groups);
        }

        public async Task<IActionResult> MostExpensive()
        {
            var movie = await _linqService.GetMostExpensiveMovieAsync();
            return View(movie);
        }
    }
}
