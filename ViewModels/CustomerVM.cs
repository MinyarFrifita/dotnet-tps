using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TP1_2_3_4.ViewModels
{
    public class CustomerVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100)]
        [Display(Name = "Nom")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Date de naissance")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Inscrit à la newsletter")]
        public bool IsSubscribedToNewsletter { get; set; }

        [Required]
        [Display(Name = "Type d'adhésion")]
        public int MembershipTypeId { get; set; }

        public IEnumerable<SelectListItem>? MembershipTypes { get; set; }
    }
}
