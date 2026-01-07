using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;
using ClassFlow.ViewModels;

namespace ClassFlow.Controllers
{
    [Authorize(Roles = "Enseignant")]
    public class EnseignantController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnseignantController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            var enseignant = await _context.Users.FindAsync(userId);

            var totalSessions = await _context.Sessions
                .Where(s => s.EnseignantId == userId)
                .CountAsync();

            var sessionsCetteSemaine = await _context.Sessions
                .Where(s => s.EnseignantId == userId && 
                           s.Date >= DateTime.Today.AddDays(-7))
                .CountAsync();

            var aVenir = await _context.Sessions
                .Where(s => s.EnseignantId == userId && s.Date > DateTime.Today)
                .CountAsync();

            var terminees = await _context.Sessions
                .Where(s => s.EnseignantId == userId && s.Date < DateTime.Today)
                .CountAsync();

            var viewModel = new EnseignantDashboardViewModel
            {
                Enseignant = enseignant,
                TotalSessions = totalSessions,
                SessionsCetteSemaine = sessionsCetteSemaine,
                AVenir = aVenir,
                Terminees = terminees
            };

            return View(viewModel);
        }

        public async Task<IActionResult> MesSessions()
        {
            var userId = _userManager.GetUserId(User);
            var sessions = await _context.Sessions
                .Where(s => s.EnseignantId == userId)
                .OrderBy(s => s.Date)
                .ToListAsync();
            return View(sessions);
        }

        public async Task<IActionResult> FichePresence(int sessionId)
        {
            var session = await _context.Sessions
                .Include(s => s.Enseignant)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return NotFound();

            var etudiants = await _context.Users
                .Where(u => u.Role == UserRole.Etudiant)
                .ToListAsync();

            ViewBag.Session = session;
            ViewBag.Etudiants = etudiants;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MarquerPresence(int sessionId, string etudiantId, bool estPresent)
        {
            var presence = await _context.Presences
                .FirstOrDefaultAsync(p => p.SessionId == sessionId && p.EtudiantId == etudiantId);

            if (presence == null)
            {
                presence = new Presence
                {
                    SessionId = sessionId,
                    EtudiantId = etudiantId,
                    EstPresent = estPresent,
                    DateVerification = DateTime.Now
                };
                _context.Presences.Add(presence);
            }
            else
            {
                presence.EstPresent = estPresent;
                presence.DateVerification = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("FichePresence", new { sessionId });
        }

        public async Task<IActionResult> Planning()
        {
            var userId = _userManager.GetUserId(User);
            var sessions = await _context.Sessions
                .Where(s => s.EnseignantId == userId)
                .OrderBy(s => s.Date)
                .ToListAsync();
            return View(sessions);
        }
    }
}