using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;

namespace ClassFlow.Controllers
{
    [Authorize(Roles = "Etudiant,Delegue")]
    public class EtudiantController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EtudiantController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            
            // Passer l'utilisateur à la vue via ViewBag
            ViewBag.User = user;
            return View();
        }

        public async Task<IActionResult> EmploiTemps()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            
            ViewBag.User = user;
            return View();
        }

        public async Task<IActionResult> Presences()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            
            ViewBag.User = user;
            return View();
        }
    }
}