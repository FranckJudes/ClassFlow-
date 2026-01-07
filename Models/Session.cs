using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClassFlow.Models
{
    public class Session
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Date")]
        public DateTime Date { get; set; }

        [Required]
        [Display(Name = "Heure début")]
        public TimeSpan HeureDebut { get; set; }

        [Required]
        [Display(Name = "Heure fin")]
        public TimeSpan HeureFin { get; set; }

        [Required]
        [Display(Name = "Salle")]
        public string Salle { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Type de session")]
        public string TypeSession { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Matière")]
        public string Matiere { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Enseignant")]
        public string EnseignantId { get; set; } = string.Empty;

        public ApplicationUser? Enseignant { get; set; }
        public List<Presence> Presences { get; set; } = new List<Presence>();
    }
}