using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;

namespace ClassFlow.Controllers
{
    [Authorize(Roles = "ChefDepartement")]
    public class ChefDepartementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChefDepartementController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new DashboardViewModel
            {
                TotalSessions = await _context.Sessions.CountAsync(),
                TotalEtudiants = await _context.Users.CountAsync(u => u.Role == UserRole.Etudiant),
                TotalEnseignants = await _context.Users.CountAsync(u => u.Role == UserRole.Enseignant),
                SessionsCetteSemaine = await _context.Sessions
                    .Where(s => s.Date >= DateTime.Today.AddDays(-7))
                    .CountAsync(),
                TotalNotationsEnseignants = await _context.PresenceEnseignants.CountAsync(),
                NoteMoyenneEnseignants = await _context.PresenceEnseignants
                    .AnyAsync() ? await _context.PresenceEnseignants.AverageAsync(p => p.NoteDelegue) : 0
            };

            return View(viewModel);
        }

        public async Task<IActionResult> GestionSessions()
        {
            var sessions = await _context.Sessions
                .Include(s => s.Enseignant)
                .OrderBy(s => s.Date)
                .ToListAsync();
            return View(sessions);
        }

        public async Task<IActionResult> ListeEtudiants()
        {
            var etudiants = await _context.Users
                .Where(u => u.Role == UserRole.Etudiant)
                .OrderBy(u => u.FullName)
                .ToListAsync();
            return View(etudiants);
        }

        public IActionResult GestionSalles()
        {
            return View();
        }

        public async Task<IActionResult> Planning()
        {
            var sessions = await _context.Sessions
                .Include(s => s.Enseignant)
                .OrderBy(s => s.Date)
                .ToListAsync();
            return View(sessions);
        }

        public IActionResult Rapports()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> NotationsEnseignants()
        {
            var notations = await _context.PresenceEnseignants
                .Include(p => p.Session)
                .Include(p => p.Enseignant)
                .Include(p => p.Delegue)
                .OrderByDescending(p => p.DateNotation)
                .ToListAsync();

            var stats = new
            {
                TotalNotations = notations.Count,
                TauxPresence = notations.Any() ? (notations.Count(p => p.EstPresent) * 100.0 / notations.Count) : 0,
                TauxPonctualite = notations.Any() ? (notations.Count(p => p.ALEheure) * 100.0 / notations.Count) : 0,
                NoteMoyenne = notations.Any() ? notations.Average(p => p.NoteDelegue) : 0
            };

            ViewBag.Stats = stats;
            return View(notations);
        }

        [HttpGet]
        public async Task<IActionResult> RapportEnseignant(string enseignantId)
        {
            var notations = await _context.PresenceEnseignants
                .Include(p => p.Session)
                .Include(p => p.Delegue)
                .Where(p => p.EnseignantId == enseignantId)
                .OrderByDescending(p => p.DateNotation)
                .ToListAsync();

            var enseignant = await _userManager.FindByIdAsync(enseignantId);
            
            if (notations.Any())
            {
                ViewBag.Stats = new
                {
                    TotalSessions = notations.Count,
                    Presence = (notations.Count(p => p.EstPresent) * 100.0 / notations.Count),
                    Ponctualite = (notations.Count(p => p.ALEheure) * 100.0 / notations.Count),
                    NoteMoyenne = notations.Average(p => p.NoteDelegue)
                };
            }

            ViewBag.Enseignant = enseignant;
            return View(notations);
        }
    }

    public class DashboardViewModel
    {
        public int TotalSessions { get; set; }
        public int TotalEtudiants { get; set; }
        public int TotalEnseignants { get; set; }
        public int SessionsCetteSemaine { get; set; }
        public int TotalNotationsEnseignants { get; set; }
        public double NoteMoyenneEnseignants { get; set; }
    }
}