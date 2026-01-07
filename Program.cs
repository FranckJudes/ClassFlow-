using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;
using ClassFlow.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Utiliser SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Créer les rôles et utilisateurs au démarrage
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Assurer que la base de données est créée
        context.Database.EnsureCreated();

        // Créer les rôles
        string[] roleNames = { "ChefDepartement", "Enseignant", "Delegue", "Etudiant" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Créer l'utilisateur chef
        var chefEmail = "chef@classflow.com";
        var chefUser = await userManager.FindByEmailAsync(chefEmail);
        if (chefUser == null)
        {
            chefUser = new ApplicationUser
            {
                UserName = chefEmail,
                Email = chefEmail,
                FullName = "Chef Département",
                Role = UserRole.ChefDepartement,
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(chefUser, "Test123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(chefUser, "ChefDepartement");
                Console.WriteLine("✅ Compte chef créé avec succès!");
            }
            else
            {
                Console.WriteLine("❌ Erreur création chef: " + string.Join(", ", result.Errors));
            }
        }

        // Créer l'utilisateur enseignant
        var enseignantEmail = "enseignant@classflow.com";
        var enseignantUser = await userManager.FindByEmailAsync(enseignantEmail);
        if (enseignantUser == null)
        {
            enseignantUser = new ApplicationUser
            {
                UserName = enseignantEmail,
                Email = enseignantEmail,
                FullName = "M. Admin",
                Role = UserRole.Enseignant,
                Specialite = "Génie Logiciel",
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(enseignantUser, "Test123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(enseignantUser, "Enseignant");
                Console.WriteLine("✅ Compte enseignant créé avec succès!");
            }
        }

        // Créer un délégué
        var delegueEmail = "delegue@classflow.com";
        var delegueUser = await userManager.FindByEmailAsync(delegueEmail);
        if (delegueUser == null)
        {
            delegueUser = new ApplicationUser
            {
                UserName = delegueEmail,
                Email = delegueEmail,
                FullName = "Délégué Classe",
                Role = UserRole.Delegue,
                Groupe = "Groupe A",
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(delegueUser, "Test123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(delegueUser, "Delegue");
                Console.WriteLine("✅ Compte délégué créé avec succès!");
            }
        }

        // Créer quelques étudiants
        for (int i = 1; i <= 3; i++)
        {
            var etudiantEmail = $"etudiant{i}@classflow.com";
            var etudiantUser = await userManager.FindByEmailAsync(etudiantEmail);
            if (etudiantUser == null)
            {
                etudiantUser = new ApplicationUser
                {
                    UserName = etudiantEmail,
                    Email = etudiantEmail,
                    FullName = $"Étudiant {i}",
                    Role = UserRole.Etudiant,
                    Groupe = i % 2 == 0 ? "Groupe B" : "Groupe A",
                    EmailConfirmed = true
                };
                
                var result = await userManager.CreateAsync(etudiantUser, "Test123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(etudiantUser, "Etudiant");
                    Console.WriteLine($"✅ Compte étudiant {i} créé avec succès!");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erreur lors de l'initialisation: {ex.Message}");
    }
}

app.Run();