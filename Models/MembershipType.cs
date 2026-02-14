using System.ComponentModel.DataAnnotations;

namespace TP1_2_3_4.Models
{
    public class MembershipType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Type d'adhésion")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La remise est requise")]
        [Display(Name = "Taux de remise (%)")]
        [Range(0, 100, ErrorMessage = "La remise doit être entre 0 et 100")]
        public int DiscountRate { get; set; }

        // TP3 - Navigation property pour la relation One-to-Many avec Customer
        public ICollection<Customer>? Customers { get; set; }
    }
}
