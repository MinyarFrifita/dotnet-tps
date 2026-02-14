using System.Text.Json;
using TP1_2_3_4.Models;
using TP1_2_3_4.Repositories;

namespace TP1_2_3_4.Services
{
    public class DataSeeder
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public DataSeeder(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        public async Task SeedMoviesFromJsonAsync()
        {
            // Vérifier si des films existent déjà
            var existingMovies = await _unitOfWork.Movies.GetAllAsync();
            if (existingMovies.Any())
            {
                return; // Déjà seedé
            }

            var jsonPath = Path.Combine(_environment.ContentRootPath, "Movies.json");
            
            if (!File.Exists(jsonPath))
            {
                return;
            }

            var jsonData = await File.ReadAllTextAsync(jsonPath);
            var movieData = JsonSerializer.Deserialize<List<MovieJsonData>>(jsonData);

            if (movieData == null || !movieData.Any())
            {
                return;
            }

            var genres = await _unitOfWork.Genres.GetAllAsync();

            foreach (var data in movieData)
            {
                var genre = genres.FirstOrDefault(g => g.Name == data.GenreName);
                if (genre == null) continue;

                var movie = new Movie
                {
                    Name = data.Name,
                    ReleaseDate = data.ReleaseDate,
                    Price = data.Price,
                    GenreId = genre.Id
                };

                await _unitOfWork.Movies.AddAsync(movie);
            }

            await _unitOfWork.CompleteAsync();
        }

        private class MovieJsonData
        {
            public string Name { get; set; } = string.Empty;
            public DateTime ReleaseDate { get; set; }
            public decimal Price { get; set; }
            public string GenreName { get; set; } = string.Empty;
        }
    }
}
