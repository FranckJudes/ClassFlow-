using System.ComponentModel.DataAnnotations;

namespace ClassFlow.ViewModels
{
    public class AddStudentViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nom complet")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Groupe")]
        public string Groupe { get; set; } = string.Empty;

        [Display(Name = "Matricule")]
        public string? Matricule { get; set; }
    }
}