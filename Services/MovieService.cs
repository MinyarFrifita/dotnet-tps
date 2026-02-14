using Microsoft.AspNetCore.Mvc.Rendering;
using TP1_2_3_4.Models;
using TP1_2_3_4.Repositories;
using TP1_2_3_4.ViewModels;

namespace TP1_2_3_4.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public MovieService(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _unitOfWork.Movies.GetMoviesWithGenreAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _unitOfWork.Movies.GetMovieWithGenreByIdAsync(id);
        }

        public async Task<bool> CreateMovieAsync(MovieVM movieVM)
        {
            var movie = new Movie
            {
                Name = movieVM.Name,
                ReleaseDate = movieVM.ReleaseDate,
                Price = movieVM.Price,
                GenreId = movieVM.GenreId
            };

            if (movieVM.ImageFile != null)
            {
                movie.ImagePath = await SaveImageAsync(movieVM.ImageFile);
            }

            await _unitOfWork.Movies.AddAsync(movie);
            var result = await _unitOfWork.CompleteAsync();
            return result > 0;
        }

        public async Task<bool> UpdateMovieAsync(MovieVM movieVM)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(movieVM.Id);
            if (movie == null) return false;

            movie.Name = movieVM.Name;
            movie.ReleaseDate = movieVM.ReleaseDate;
            movie.Price = movieVM.Price;
            movie.GenreId = movieVM.GenreId;

            if (movieVM.ImageFile != null)
            {
                // Supprimer l'ancienne image
                if (!string.IsNullOrEmpty(movie.ImagePath))
                {
                    DeleteImage(movie.ImagePath);
                }
                movie.ImagePath = await SaveImageAsync(movieVM.ImageFile);
            }

            _unitOfWork.Movies.Update(movie);
            var result = await _unitOfWork.CompleteAsync();
            return result > 0;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null) return false;

            if (!string.IsNullOrEmpty(movie.ImagePath))
            {
                DeleteImage(movie.ImagePath);
            }

            _unitOfWork.Movies.Remove(movie);
            var result = await _unitOfWork.CompleteAsync();
            return result > 0;
        }

        public async Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm)
        {
            var allMovies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            
            if (string.IsNullOrWhiteSpace(searchTerm))
                return allMovies;

            return allMovies.Where(m => 
                m.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (m.Genre != null && m.Genre.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            );
        }

        public async Task<MovieVM?> GetMovieVMForEditAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null) return null;

            var genres = await _unitOfWork.Genres.GetAllAsync();

            return new MovieVM
            {
                Id = movie.Id,
                Name = movie.Name,
                ReleaseDate = movie.ReleaseDate,
                Price = movie.Price,
                GenreId = movie.GenreId,
                ExistingImagePath = movie.ImagePath,
                Genres = genres.Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
            };
        }

        public async Task<MovieVM> GetMovieVMForCreateAsync()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();

            return new MovieVM
            {
                ReleaseDate = DateTime.Today,
                Genres = genres.Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
            };
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "movies");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/movies/" + uniqueFileName;
        }

        private void DeleteImage(string imagePath)
        {
            var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
