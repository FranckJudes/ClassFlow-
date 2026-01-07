using System;
using System.ComponentModel.DataAnnotations;

namespace ClassFlow.Models
{
    public class Presence
    {
        public int Id { get; set; }

        [Required]
        public int SessionId { get; set; }

        [Required]
        public string EtudiantId { get; set; } = string.Empty;

        [Display(Name = "Présent")]
        public bool EstPresent { get; set; } = false;

        [Display(Name = "Date de vérification")]
        public DateTime DateVerification { get; set; } = DateTime.Now;

        public Session? Session { get; set; }
        public ApplicationUser? Etudiant { get; set; }
    }
}