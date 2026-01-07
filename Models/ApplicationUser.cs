using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ClassFlow.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [Display(Name = "Nom complet")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rôle")]
        public UserRole Role { get; set; }

        [Display(Name = "Numéro étudiant/enseignant")]
        public string? Matricule { get; set; }

        public string? Groupe { get; set; }
        
        public string? Specialite { get; set; }
    }
}