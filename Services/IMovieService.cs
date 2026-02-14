using TP1_2_3_4.Models;
using TP1_2_3_4.ViewModels;

namespace TP1_2_3_4.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<bool> CreateMovieAsync(MovieVM movieVM);
        Task<bool> UpdateMovieAsync(MovieVM movieVM);
        Task<bool> DeleteMovieAsync(int id);
        Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm);
        Task<MovieVM?> GetMovieVMForEditAsync(int id);
        Task<MovieVM> GetMovieVMForCreateAsync();
    }
}
