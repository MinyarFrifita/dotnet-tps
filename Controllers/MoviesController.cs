using Microsoft.AspNetCore.Mvc;
using TP1_2_3_4.Services;
using TP1_2_3_4.ViewModels;

namespace TP1_2_3_4.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string searchTerm)
        {
            IEnumerable<Models.Movie> movies;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                movies = await _movieService.GetAllMoviesAsync();
            }
            else
            {
                movies = await _movieService.SearchMoviesAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }

            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = await _movieService.GetMovieVMForCreateAsync();
            return View(viewModel);
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieVM movieVM)
        {
            if (ModelState.IsValid)
            {
                var result = await _movieService.CreateMovieAsync(movieVM);
                if (result)
                {
                    TempData["SuccessMessage"] = "Film créé avec succès!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Erreur lors de la création du film");
            }

            movieVM = await _movieService.GetMovieVMForCreateAsync();
            return View(movieVM);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var viewModel = await _movieService.GetMovieVMForEditAsync(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MovieVM movieVM)
        {
            if (id != movieVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await _movieService.UpdateMovieAsync(movieVM);
                if (result)
                {
                    TempData["SuccessMessage"] = "Film modifié avec succès!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Erreur lors de la modification du film");
            }

            ViewModels = await _movieService.GetMovieVMForEditAsync(id);
            return View(ViewModels);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _movieService.DeleteMovieAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Film supprimé avec succès!";
            }
            else
            {
                TempData["ErrorMessage"] = "Erreur lors de la suppression du film";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
