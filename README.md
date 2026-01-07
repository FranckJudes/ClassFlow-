# ClassFlow

Application web ASP.NET Core pour la gestion de classe, des présences et des sessions de cours.

## Prérequis

- .NET 6.0 SDK ou supérieur
- Un navigateur web moderne

## Démarrage rapide

### 1. Restaurer les dépendances

```bash
dotnet restore
```

### 2. Construire le projet

```bash
dotnet build
```

### 3. Lancer l'application

```bash
dotnet run
```

L'application sera accessible à l'adresse :
- **HTTP** : http://localhost:5269
- **HTTPS** : https://localhost:7288

Le navigateur s'ouvrira automatiquement.

## Base de données

Le projet utilise SQLite comme base de données. La base de données `ClassFlow.db` sera créée automatiquement au premier lancement.

## Comptes utilisateurs par défaut

Le système crée automatiquement les comptes suivants au démarrage (mot de passe : `Test123!`) :

### Chef de Département
- **Email** : chef@classflow.com
- **Mot de passe** : Test123!
- **Rôle** : ChefDepartement

### Enseignant
- **Email** : enseignant@classflow.com
- **Mot de passe** : Test123!
- **Rôle** : Enseignant

### Délégué
- **Email** : delegue@classflow.com
- **Mot de passe** : Test123!
- **Rôle** : Delegue

### Étudiants
- **Email** : etudiant1@classflow.com, etudiant2@classflow.com, etudiant3@classflow.com
- **Mot de passe** : Test123!
- **Rôle** : Etudiant

## Fonctionnalités

- Gestion des utilisateurs avec rôles (Chef de Département, Enseignant, Délégué, Étudiant)
- Gestion des présences
- Gestion des sessions de cours
- Tableaux de bord par rôle
- Système de notation

## Structure du projet

```
ClassFlow/
├── Controllers/          # Contrôleurs MVC
├── Models/              # Modèles de données
├── Views/               # Vues Razor
├── Data/                # Contexte de base de données et migrations
├── Services/            # Services métier
└── ViewModels/          # Modèles de vue
```

## Développement

### Appliquer les migrations (si nécessaire)

```bash
dotnet ef database update
```

### Créer une nouvelle migration

```bash
dotnet ef migrations add NomDeLaMigration
```

## Notes

- Les mots de passe minimaux ont été configurés à 4 caractères pour faciliter le développement
- La confirmation d'email est désactivée en mode développement
- Les migrations sont appliquées automatiquement au démarrage si la base de données n'existe pas

