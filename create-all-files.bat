@echo off
cd /d "C:\Users\MR-loic\Desktop\ClassFlow"

echo Création des fichiers...

REM Créer la vue Home/Index
(
echo @{
echo     ViewData["Title"] = "ClassFlow - Gestion des TD/TP";
echo }
echo.
echo <div class="container">
echo     <div class="row justify-content-center align-items-center min-vh-100">
echo         <div class="col-md-8 text-center">
echo             <div class="mb-5">
echo                 <i class="bi bi-calendar-check display-1 text-primary"></i>
echo                 <h1 class="display-4 fw-bold text-primary mt-3">Bienvenue sur ClassFlow</h1>
echo                 <p class="lead">Application web destinée à la gestion des TD et TP au sein du Département d'informatique</p>
echo             </div>
echo.
echo             <div class="row g-4 mb-5">
echo                 <div class="col-md-4">
echo                     <div class="card border-primary h-100">
echo                         <div class="card-body text-center">
echo                             <i class="bi bi-people fs-1 text-primary mb-3"></i>
echo                             <h5 class="card-title">Gestion des Sessions</h5>
echo                             <p class="card-text">Planifiez et gérez vos sessions de TD/TP facilement</p>
echo                         </div>
echo                     </div>
echo                 </div>
echo                 <div class="col-md-4">
echo                     <div class="card border-success h-100">
echo                         <div class="card-body text-center">
echo                             <i class="bi bi-clipboard-check fs-1 text-success mb-3"></i>
echo                             <h5 class="card-title">Fiches de Présence</h5>
echo                             <p class="card-text">Marquez et suivez les présences en temps réel</p>
echo                         </div>
echo                     </div>
echo                 </div>
echo                 <div class="col-md-4">
echo                     <div class="card border-info h-100">
echo                         <div class="card-body text-center">
echo                             <i class="bi bi-calendar-week fs-1 text-info mb-3"></i>
echo                             <h5 class="card-title">Planning</h5>
echo                             <p class="card-text">Visualisez votre emploi du temps et vos sessions</p>
echo                         </div>
echo                     </div>
echo                 </div>
echo             </div>
echo.
echo             <div class="card shadow-lg">
echo                 <div class="card-body p-5">
echo                     <h3 class="text-center mb-4">Accédez à votre espace</h3>
echo                     
echo                     @if (!User.Identity.IsAuthenticated)
echo                     {
echo                         <div class="row">
echo                             <div class="col-md-6">
echo                                 <h5>Nouveau utilisateur ?</h5>
echo                                 <p>Créez votre compte pour accéder à toutes les fonctionnalités</p>
echo                                 <a asp-area="Identity" asp-page="/Account/Register" class="btn btn-outline-primary btn-lg w-100">
echo                                     <i class="bi bi-person-plus"></i> Créer un compte
echo                                 </a>
echo                             </div>
echo                             <div class="col-md-6">
echo                                 <h5>Déjà inscrit ?</h5>
echo                                 <p>Connectez-vous pour accéder à votre tableau de bord</p>
echo                                 <a asp-area="Identity" asp-page="/Account/Login" class="btn btn-primary btn-lg w-100">
echo                                     <i class="bi bi-box-arrow-in-right"></i> Se connecter
echo                                 </a>
echo                             </div>
echo                         </div>
echo                     }
echo                     else
echo                     {
echo                         <div class="text-center">
echo                             <p class="mb-4">Bienvenue <strong>@User.Identity.Name</strong></p>
echo                             <a asp-controller="Home" asp-action="Dashboard" class="btn btn-primary btn-lg">
echo                                 <i class="bi bi-speedometer2"></i> Accéder au Tableau de Bord
echo                             </a>
echo                         </div>
echo                     }
echo.
echo                     <hr class="my-4">
echo.
echo                     <div class="text-center text-muted">
echo                         <small>
echo                             <i class="bi bi-info-circle"></i> 
echo                             ClassFlow est optimisé pour : Chef de Département, Enseignants, Délégués et Étudiants
echo                         </small>
echo                     </div>
echo                 </div>
echo             </div>
echo         </div>
echo     </div>
echo </div>
) > Views\Home\Index.cshtml

echo Fichiers créés avec succès!
echo.
echo Maintenant, exécutez:
echo 1. dotnet build
echo 2. dotnet run
pause