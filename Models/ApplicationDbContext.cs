using Microsoft.EntityFrameworkCore;
using TP1_2_3_4.Interceptors;

namespace TP1_2_3_4.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(new AuditInterceptor());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.MembershipType)
                .WithMany(mt => mt.Customers)
                .HasForeignKey(c => c.MembershipTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed MembershipTypes
            modelBuilder.Entity<MembershipType>().HasData(
                new MembershipType { Id = 1, Name = "Pay as You Go", DurationInMonths = 0, DiscountRate = 0, SignUpFee = 0 },
                new MembershipType { Id = 2, Name = "Monthly", DurationInMonths = 1, DiscountRate = 10, SignUpFee = 5 },
                new MembershipType { Id = 3, Name = "Quarterly", DurationInMonths = 3, DiscountRate = 15, SignUpFee = 10 },
                new MembershipType { Id = 4, Name = "Annual", DurationInMonths = 12, DiscountRate = 20, SignUpFee = 15 }
            );

            // Seed Genres
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action", Description = "Films d'action et aventure", CreatedAt = DateTime.Now },
                new Genre { Id = 2, Name = "Comedy", Description = "Films comiques", CreatedAt = DateTime.Now },
                new Genre { Id = 3, Name = "Drama", Description = "Films dramatiques", CreatedAt = DateTime.Now },
                new Genre { Id = 4, Name = "Horror", Description = "Films d'horreur", CreatedAt = DateTime.Now },
                new Genre { Id = 5, Name = "Sci-Fi", Description = "Science-fiction", CreatedAt = DateTime.Now },
                new Genre { Id = 6, Name = "Crime", Description = "Films policiers", CreatedAt = DateTime.Now },
                new Genre { Id = 7, Name = "Thriller", Description = "Films à suspense", CreatedAt = DateTime.Now },
                new Genre { Id = 8, Name = "War", Description = "Films de guerre", CreatedAt = DateTime.Now }
            );

            // Index pour améliorer les performances
            modelBuilder.Entity<Movie>()
                .HasIndex(m => m.Name);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();
        }
    }
}
