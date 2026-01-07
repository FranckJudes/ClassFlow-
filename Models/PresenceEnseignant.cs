using System;
using System.ComponentModel.DataAnnotations;

namespace ClassFlow.Models
{
    public class PresenceEnseignant
    {
        public int Id { get; set; }

        [Required]
        public int SessionId { get; set; }

        [Required]
        public string EnseignantId { get; set; } = string.Empty;

        [Display(Name = "Présent")]
        public bool EstPresent { get; set; } = false;

        [Display(Name = "À l'heure")]
        public bool ALEheure { get; set; } = true;

        [Display(Name = "Note du délégué")]
        [Range(1, 5)]
        public int NoteDelegue { get; set; } = 5;

        [Display(Name = "Commentaire")]
        [StringLength(500)]
        public string? Commentaire { get; set; }

        [Display(Name = "Noté par (délégué)")]
        public string DelegueId { get; set; } = string.Empty;

        [Display(Name = "Date de notation")]
        public DateTime DateNotation { get; set; } = DateTime.Now;

        // Navigation properties
        public Session? Session { get; set; }
        public ApplicationUser? Enseignant { get; set; }
        public ApplicationUser? Delegue { get; set; }
    }
}