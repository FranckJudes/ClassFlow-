using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;
using System.ComponentModel.DataAnnotations;

namespace ClassFlow.Controllers
{
    [Authorize(Roles = "Delegue")]
    public class DelegueController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DelegueController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // NOUVEAU : Notation des enseignants par le délégué
        [HttpGet]
        public async Task<IActionResult> NoterEnseignants()
        {
            var delegue = await _userManager.GetUserAsync(User);
            if (delegue == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            // Récupérer les sessions de la semaine pour le groupe du délégué
            var debutSemaine = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            var finSemaine = debutSemaine.AddDays(7);

            var sessions = await _context.Sessions
                .Include(s => s.Enseignant)
                .Where(s => s.Date >= debutSemaine && s.Date <= finSemaine)
                .OrderBy(s => s.Date)
                .ThenBy(s => s.HeureDebut)
                .ToListAsync();

            ViewBag.Delegue = delegue;
            ViewBag.Sessions = sessions;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> NoterEnseignant(int sessionId, bool estPresent, bool aLEheure, int noteDelegue, string commentaire)
        {
            var delegue = await _userManager.GetUserAsync(User);
            if (delegue == null) 
                return Json(new { success = false, message = "Utilisateur non trouvé" });

            var session = await _context.Sessions
                .Include(s => s.Enseignant)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return Json(new { success = false, message = "Session non trouvée" });

            // Vérifier si une notation existe déjà
            var presenceExistante = await _context.PresenceEnseignants
                .FirstOrDefaultAsync(p => p.SessionId == sessionId && p.DelegueId == delegue.Id);

            if (presenceExistante == null)
            {
                // Créer une nouvelle notation
                var presenceEnseignant = new PresenceEnseignant
                {
                    SessionId = sessionId,
                    EnseignantId = session.EnseignantId,
                    EstPresent = estPresent,
                    ALEheure = aLEheure,
                    NoteDelegue = noteDelegue,
                    Commentaire = commentaire,
                    DelegueId = delegue.Id,
                    DateNotation = DateTime.Now
                };

                _context.PresenceEnseignants.Add(presenceEnseignant);
            }
            else
            {
                // Mettre à jour la notation existante
                presenceExistante.EstPresent = estPresent;
                presenceExistante.ALEheure = aLEheure;
                presenceExistante.NoteDelegue = noteDelegue;
                presenceExistante.Commentaire = commentaire;
                presenceExistante.DateNotation = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = "Enseignant noté avec succès",
                enseignant = session.Enseignant?.FullName,
                date = session.Date.ToString("dd/MM/yyyy")
            });
        }

        // NOUVEAU : Historique des notations par ce délégué
        [HttpGet]
        public async Task<IActionResult> MesNotations()
        {
            var delegue = await _userManager.GetUserAsync(User);
            if (delegue == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            var notations = await _context.PresenceEnseignants
                .Include(p => p.Session)
                .Include(p => p.Enseignant)
                .Where(p => p.DelegueId == delegue.Id)
                .OrderByDescending(p => p.DateNotation)
                .ToListAsync();

            ViewBag.Delegue = delegue;
            return View(notations);
        }

        // EXISTANT : Fiche de présence des étudiants
        public async Task<IActionResult> FichePresenceClasse()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            var etudiants = await _context.Users
                .Where(u => u.Role == UserRole.Etudiant && u.Groupe == user.Groupe)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var sessions = await _context.Sessions
                .Where(s => s.Date >= DateTime.Today.AddDays(-30))
                .OrderByDescending(s => s.Date)
                .Include(s => s.Enseignant)
                .ToListAsync();

            ViewBag.Etudiants = etudiants;
            ViewBag.Sessions = sessions;
            ViewBag.User = user;

            return View();
        }

        // EXISTANT : Statistiques
        public async Task<IActionResult> StatistiquesClasse()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            var stats = await GetClassStatistics(user.Groupe ?? "Groupe A");
            return View(stats);
        }

        private async Task<ClassStatisticsViewModel> GetClassStatistics(string groupe)
        {
            var etudiants = await _context.Users
                .Where(u => u.Role == UserRole.Etudiant && u.Groupe == groupe)
                .ToListAsync();

            var statsList = new List<StudentStat>();
            foreach (var etudiant in etudiants)
            {
                var presences = await _context.Presences
                    .Where(p => p.EtudiantId == etudiant.Id && p.EstPresent)
                    .CountAsync();

                var totalSessions = await _context.Presences
                    .Where(p => p.EtudiantId == etudiant.Id)
                    .CountAsync();

                var taux = totalSessions > 0 ? (presences * 100.0 / totalSessions) : 0;

                statsList.Add(new StudentStat
                {
                    Etudiant = etudiant,
                    Presences = presences,
                    TotalSessions = totalSessions,
                    TauxPresence = taux
                });
            }

            return new ClassStatisticsViewModel
            {
                Groupe = groupe,
                TotalEtudiants = etudiants.Count,
                StatsEtudiants = statsList.OrderByDescending(s => s.TauxPresence).ToList(),
                TauxPresenceMoyen = statsList.Any() ? statsList.Average(s => s.TauxPresence) : 0
            };
        }
    }

    // Déplacez ces classes en dehors du contrôleur
    public class ClassStatisticsViewModel
    {
        public string Groupe { get; set; } = string.Empty;
        public int TotalEtudiants { get; set; }
        public List<StudentStat> StatsEtudiants { get; set; } = new List<StudentStat>();
        public double TauxPresenceMoyen { get; set; }
    }

    public class StudentStat
    {
        public ApplicationUser? Etudiant { get; set; }
        public int Presences { get; set; }
        public int TotalSessions { get; set; }
        public double TauxPresence { get; set; }
    }
}