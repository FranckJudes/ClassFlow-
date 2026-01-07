using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ClassFlow.Models;

namespace ClassFlow.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account", new { area = "Identity" });

            return user.Role switch
            {
                UserRole.ChefDepartement => RedirectToAction("Dashboard", "ChefDepartement"),
                UserRole.Enseignant => RedirectToAction("Dashboard", "Enseignant"),
                UserRole.Delegue => RedirectToAction("Dashboard", "Etudiant"),
                UserRole.Etudiant => RedirectToAction("Dashboard", "Etudiant"),
                _ => RedirectToAction("Login", "Account", new { area = "Identity" })
            };
        }
    }
}