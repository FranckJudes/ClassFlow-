using ClassFlow.Models;
using System.Collections.Generic;

namespace ClassFlow.ViewModels
{
    public class EnseignantDashboardViewModel
    {
        public ApplicationUser? Enseignant { get; set; }
        public int TotalSessions { get; set; }
        public int SessionsCetteSemaine { get; set; }
        public int AVenir { get; set; }
        public int Terminees { get; set; }
        public List<Session>? ProchainesSessions { get; set; }
    }
}