# Puissance 4 — SAE 2.1 / 2.2

Jeu de Puissance 4 en C# / .NET 10, avec moteur de jeu, intelligence artificielle adverse et interface graphique WPF. Projet réalisé dans le cadre des SAE 2.1 et 2.2 du BUT Informatique (IUT d'Amiens / UPJV).

## Équipe

- Terrence Vulquin
- Noa Bernier
- Isack Rollet
- Raphael Rollant

## Fonctionnalités

- Grille entièrement configurable (nombre de lignes, de colonnes, de pions à aligner pour gagner)
- Mode Joueur vs Joueur et Joueur vs IA, avec 4 niveaux de difficulté
- IA basée sur l'algorithme **Minimax avec élagage Alpha-Bêta**, profondeur de recherche réglable selon la difficulté
- Chrono par tour, activable et configurable (limite de temps par coup)
- Sauvegarde et reprise de partie (export JSON)
- Personnalisation de l'interface : thèmes (clair, sombre, rétro, contraste élevé), couleur des joueurs, forme des jetons, taille de police
- Accessibilité : thème contraste élevé, rappels de pause configurables, overlays règles et tutoriel au démarrage

## Stack technique

- **C# / .NET 10**, WPF pour l'interface
- Tests : **xUnit** (moteur de jeu) et **MSTest** (logique de l'IA)

## Structure du projet

| Dossier | Contenu |
|---|---|
| `BackEndPuissance4/` | Moteur de jeu : `Plateau`, `Joueur` / `JoueurIA` / `JoueurReel`, `Partie`, `Configuration`, `Chrono`, `GestionnaireSauvegarde`, `EvaluateurHeuristique`, `NoeudDecision` |
| `InterfacePuissance4/` | Interface WPF : menu principal, sélection du mode, paramètres de partie, fenêtre de jeu, fin de partie |
| `TestsPuissance4/` | Tests unitaires du moteur de jeu (xUnit) |
| `TestJoueurIA/` | Tests unitaires dédiés à l'IA (MSTest) |
| `CLASSES.md` | Documentation détaillée des classes du backend |
| `Interface.md` | Documentation détaillée de l'interface WPF |

## Prérequis et démarrage

Les projets ciblent `net10.0-windows` et utilisent WPF : il faut Windows et le SDK .NET 10 installés.

Depuis la racine du dépôt :

```powershell
dotnet run --project InterfacePuissance4/InterfacePuissance4.csproj
```

## Tests

```powershell
dotnet test TestsPuissance4/TestsPuissance4.csproj
dotnet test TestJoueurIA/TestJoueurIA.csproj
```

## Ce que ce projet m'a appris
- Conception d'une IA de jeu (exploration d'arbre de coups, évaluation de positions)
- Séparation logique métier / interface (WPF)
- Travail en équipe sur un projet académique structuré (SAE)

## Contribution

Merci de créer une branche secondaire par fonctionnalité (`feature/...`) et de ne pousser sur `main` qu'une fois le code testé et sans bug.
