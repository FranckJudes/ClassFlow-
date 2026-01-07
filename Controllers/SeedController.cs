using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;

namespace ClassFlow.Controllers
{
    public class SeedController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SeedController(ApplicationDbContext context, 
                            UserManager<ApplicationUser> userManager,
                            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Initialize()
        {
            try
            {
                // Créer les rôles
                var roles = new[] { "ChefDepartement", "Enseignant", "Delegue", "Etudiant" };
                
                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // Créer un chef de département
                var chef = new ApplicationUser
                {
                    UserName = "chef@classflow.com",
                    Email = "chef@classflow.com",
                    FullName = "Chef Département",
                    Role = UserRole.ChefDepartement,
                    EmailConfirmed = true
                };

                if (await _userManager.FindByEmailAsync(chef.Email) == null)
                {
                    var result = await _userManager.CreateAsync(chef, "Test123!");
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(chef, "ChefDepartement");
                    }
                }

                // Créer un enseignant
                var enseignant = new ApplicationUser
                {
                    UserName = "enseignant@classflow.com",
                    Email = "enseignant@classflow.com",
                    FullName = "M. Admin",
                    Role = UserRole.Enseignant,
                    Specialite = "Génie Logiciel",
                    EmailConfirmed = true
                };

                if (await _userManager.FindByEmailAsync(enseignant.Email) == null)
                {
                    var result = await _userManager.CreateAsync(enseignant, "Test123!");
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(enseignant, "Enseignant");
                    }
                }

                // Créer un délégué
                var delegue = new ApplicationUser
                {
                    UserName = "delegue@classflow.com",
                    Email = "delegue@classflow.com",
                    FullName = "Délégué Classe",
                    Role = UserRole.Delegue,
                    Groupe = "Groupe A",
                    EmailConfirmed = true
                };

                if (await _userManager.FindByEmailAsync(delegue.Email) == null)
                {
                    var result = await _userManager.CreateAsync(delegue, "Test123!");
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(delegue, "Delegue");
                    }
                }

                // Créer des étudiants
                var groupes = new[] { "Groupe A", "Groupe B" };
                for (int i = 1; i <= 5; i++)
                {
                    var etudiant = new ApplicationUser
                    {
                        UserName = $"etudiant{i}@classflow.com",
                        Email = $"etudiant{i}@classflow.com",
                        FullName = $"Étudiant {i}",
                        Role = UserRole.Etudiant,
                        Groupe = groupes[i % 2],
                        EmailConfirmed = true
                    };

                    if (await _userManager.FindByEmailAsync(etudiant.Email) == null)
                    {
                        var result = await _userManager.CreateAsync(etudiant, "Test123!");
                        if (result.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(etudiant, "Etudiant");
                        }
                    }
                }

                // Créer des sessions de test
                if (!await _context.Sessions.AnyAsync())
                {
                    var sessions = new List<Session>
                    {
                        new Session
                        {
                            Date = DateTime.Today.AddDays(1),
                            HeureDebut = new TimeSpan(8, 0, 0),
                            HeureFin = new TimeSpan(10, 0, 0),
                            Salle = "Amphithéâtre",
                            TypeSession = "Cours",
                            Matiere = "Génie Logiciel",
                            EnseignantId = enseignant.Id
                        },
                        new Session
                        {
                            Date = DateTime.Today.AddDays(2),
                            HeureDebut = new TimeSpan(11, 0, 0),
                            HeureFin = new TimeSpan(13, 0, 0),
                            Salle = "Salle d'informatique",
                            TypeSession = "TP",
                            Matiere = "Base de données",
                            EnseignantId = enseignant.Id
                        },
                        new Session
                        {
                            Date = DateTime.Today.AddDays(3),
                            HeureDebut = new TimeSpan(14, 0, 0),
                            HeureFin = new TimeSpan(16, 0, 0),
                            Salle = "Salle de TP",
                            TypeSession = "TD",
                            Matiere = "Algorithmique",
                            EnseignantId = enseignant.Id
                        }
                    };

                    await _context.Sessions.AddRangeAsync(sessions);
                    await _context.SaveChangesAsync();
                }

                return Content("Base de données initialisée avec succès!<br><br>" +
                             "<strong>Comptes de test :</strong><br>" +
                             "Chef: chef@classflow.com / Test123!<br>" +
                             "Enseignant: enseignant@classflow.com / Test123!<br>" +
                             "Délégué: delegue@classflow.com / Test123!<br>" +
                             "Étudiants: etudiant1@classflow.com à etudiant5@classflow.com / Test123!<br><br>" +
                             "<a href='/Identity/Account/Login'>Aller à la page de connexion</a>");
            }
            catch (Exception ex)
            {
                return Content($"Erreur lors de l'initialisation: {ex.Message}<br>{ex.StackTrace}");
            }
        }
    }
}