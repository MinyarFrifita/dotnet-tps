using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TP1_2_3_4.ViewModels
{
    public class MovieVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du film est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Titre du film")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de sortie est requise")]
        [Display(Name = "Date de sortie")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0, 1000, ErrorMessage = "Le prix doit être entre 0 et 1000")]
        [Display(Name = "Prix")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Le genre est requis")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        [Display(Name = "Image du film")]
        public IFormFile? ImageFile { get; set; }

        public string? ExistingImagePath { get; set; }

        public IEnumerable<SelectListItem>? Genres { get; set; }
    }
}
