using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP1_2_3_4.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nom du client")]
        public string Name { get; set; } = string.Empty;

        // TP4 - LINQ Query 4: Propriété IsSubscribed pour newsletter
        [Display(Name = "Abonné à la newsletter")]
        public bool IsSubscribed { get; set; }

        // TP3 - Relation avec MembershipType (Many-to-One)
        [Display(Name = "Type d'adhésion")]
        public int? MembershipTypeId { get; set; }

        [ForeignKey("MembershipTypeId")]
        public MembershipType? MembershipType { get; set; }
    }
}
