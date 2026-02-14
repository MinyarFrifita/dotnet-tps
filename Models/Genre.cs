using System.ComponentModel.DataAnnotations;

namespace TP1_2_3_4.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du genre est requis")]
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Nom du genre")]
        public string Name { get; set; } = string.Empty;

        // TP2 - Navigation property pour la relation One-to-Many avec Movie
        public ICollection<Movie>? Movies { get; set; }
    }
}
