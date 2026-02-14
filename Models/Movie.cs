using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP1_2_3_4.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du film est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Titre du film")]
        public string Name { get; set; } = string.Empty;

        // TP3 - Ajout de la propriété DateAjoutMovie
        [Display(Name = "Date d'ajout")]
        [DataType(DataType.Date)]
        public DateTime? DateAjoutMovie { get; set; }

        // TP3 - Ajout de la propriété Stock
        [Required(ErrorMessage = "Le stock est requis")]
        [Display(Name = "Stock disponible")]
        [Range(0, 1000, ErrorMessage = "Le stock doit être entre 0 et 1000")]
        public int Stock { get; set; }

        // TP3 - Ajout de la propriété ImageFile
        [Display(Name = "Image du film")]
        public string? ImageFile { get; set; }

        // TP2 - Relation avec Genre (Many-to-One)
        [Required(ErrorMessage = "Le genre est requis")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }
    }
}
