namespace TP1_2_3_4.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IMovieRepository Movies { get; }
        IGenreRepository Genres { get; }
        IRepository<Models.Customer> Customers { get; }
        IRepository<Models.MembershipType> MembershipTypes { get; }
        
        Task<int> CompleteAsync();
    }
}
