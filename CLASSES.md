# Documentation — BackEndPuissance4

Namespace : `BackEndPuissance4`  
Projet : Puissance 4 en C# / .NET 10

---


## Sommaire

1. [Configuration](#1-configuration)
2. [Plateau](#2-plateau)
3. [Joueur](#3-joueur-abstraite)
4. [JoueurReel](#4-joueurreel)
5. [Chrono](#5-chrono)
6. [Partie](#6-partie)
7. [GestionnaireSauvegarde](#7-gestionnairesauvegarde)
8. [Exemple d'utilisation complète](#8-exemple-dutilisation-complète)

---

## 1. Configuration

**Rôle** : Regroupe tous les paramètres d'une partie avant son lancement. C'est le seul objet que `Partie` lit pour configurer le reste du système.

### Constructeur

```csharp
Configuration config = new Configuration(
    nbLignes: 6,
    nbColonnes: 7,
    nbAligner: 4,
    tempsLimiteParTour: 30,
    chronoActif: true,
    difficulteIA: 2       // entre 1 (facile) et 4 (difficile)
);
```

### Propriétés (lecture/écriture)

| Propriété | Type | Description |
|---|---|---|
| `NbLignes` | `int` | Nombre de lignes de la grille |
| `NbColonnes` | `int` | Nombre de colonnes de la grille |
| `NbAligner` | `int` | Nombre de pions à aligner pour gagner |
| `TempsLimiteParTour` | `int` | Durée maximale d'un tour en secondes |
| `ChronoActif` | `bool` | Active ou désactive le chrono |
| `DifficulteIA` | `int` | Niveau de l'IA (1–4, clampé automatiquement) |

### Méthodes

#### `ValiderParametres() → bool`
Vérifie que les paramètres sont cohérents avant de lancer la partie.  
Retourne `false` si par exemple `NbAligner` est supérieur à la fois à `NbLignes` et `NbColonnes`.

```csharp
if (!config.ValiderParametres())
    // afficher une erreur à l'utilisateur
```

#### `GetProfondeurIA() → int`
Convertit le niveau de difficulté en profondeur de recherche pour l'algorithme MinMax.  
Niveau 1 → profondeur 2, niveau 4 → profondeur 8.

```csharp
int profondeur = config.GetProfondeurIA(); // utilisé par JoueurIA
```

---

## 2. Plateau

**Rôle** : Représente la grille de jeu. Gère la gravité des pions, la validation des coups et la détection de victoire.

### Constructeur

```csharp
Plateau plateau = new Plateau(config);
```

### Propriétés (lecture seule)

| Propriété | Type | Description |
|---|---|---|
| `Grille` | `int[,]` | Tableau 2D de la grille (0 = vide, 1 = joueur 1, 2 = joueur 2) |
| `NbPionsPoses` | `int` | Nombre total de pions posés |
| `DernierCoup` | `(int ligne, int colonne)` | Position du dernier pion posé |
| `Config` | `Configuration` | Paramètres associés à ce plateau |

### Méthodes

#### `EstCoupValide(int colonne) → bool`
Vérifie qu'une colonne existe et n'est pas pleine. À appeler avant `PlacerPion`.

```csharp
if (plateau.EstCoupValide(3))
    plateau.PlacerPion(3, joueurId);
```

#### `PlacerPion(int colonne, int id) → bool`
Place le pion du joueur `id` dans la colonne en simulant la gravité (le pion tombe en bas).  
Met à jour `DernierCoup` et `NbPionsPoses`. Retourne `false` si la colonne est invalide.

```csharp
bool pose = plateau.PlacerPion(colonne: 2, id: 1);
```

#### `VerifierGagnant() → bool`
Vérifie si le dernier coup posé crée un alignement gagnant (horizontal, vertical, diagonale).  
À appeler immédiatement après `PlacerPion`.

```csharp
if (plateau.VerifierGagnant())
    // le joueur qui vient de jouer a gagné
```

#### `VerifierGrillePleine() → bool`
Retourne `true` si toutes les cases sont occupées (match nul possible). Vérification en O(1).

```csharp
if (plateau.VerifierGrillePleine())
    // match nul
```

#### `Vider()`
Réinitialise complètement la grille pour démarrer une nouvelle manche. Ne recréé pas l'objet.

```csharp
plateau.Vider();
```

#### `Copier() → Plateau`
Retourne une copie profonde du plateau. Utilisée par l'IA pour simuler des coups sans altérer la vraie grille.

```csharp
Plateau simulation = plateau.Copier();
```

#### `RestaurerEtat(int[,] grilleSource, int nbPions)`
Restaure la grille depuis une sauvegarde. Appelée uniquement par `GestionnaireSauvegarde`.

---

## 3. Joueur (abstraite)

**Rôle** : Modèle commun à tout participant. Ne peut pas être instanciée directement.  
Les deux implémentations concrètes sont `JoueurReel` (humain) et `JoueurIA` (à venir).

### Propriétés (lecture seule)

| Propriété | Type | Description |
|---|---|---|
| `Id` | `int` | Identifiant du joueur (1 ou 2) |
| `NbPoints` | `int` | Score cumulé sur toute la session |

### Méthodes

#### `JouerCoup(Plateau plateau)` — abstraite
Demande au joueur de choisir et poser un pion. Implémentée différemment dans chaque sous-classe.

#### `Abandonner()`
Passe `aAbandonne` à `true`. Signale un forfait volontaire à `Partie`.

```csharp
joueur.Abandonner(); // déclenché par un bouton "Abandonner" dans l'UI
```

#### `AjouterPoint()`
Incrémente le score d'une unité. Appelée par `Partie` après chaque victoire.

#### `ResetEtat()`
Remet `aAbandonne` à `false` sans toucher au score. Appelée entre deux manches.

#### `GetAbandon() → bool`
Retourne `true` si le joueur a déclaré forfait.

```csharp
if (joueur.GetAbandon())
    // fin de manche par forfait
```

#### `GetType() → int`
Retourne `0` pour un joueur réel, `1` pour une IA.

#### `RestaurerPoints(int points)`
Restaure le score depuis une sauvegarde. Appelée uniquement par `GestionnaireSauvegarde`.

---

## 4. JoueurReel

**Rôle** : Implémentation concrète de `Joueur` pour un joueur humain. Fait le lien entre l'interface utilisateur et le moteur de jeu sans contenir de code graphique.

### Constructeur

```csharp
JoueurReel joueur = new JoueurReel(id: 1);
```

### Propriété — délégué UI

#### `DemanderColonne` — `Func<int>`
Doit être assigné par l'interface utilisateur avant d'appeler `JouerCoup`.  
Ce délégué est appelé en boucle jusqu'à ce qu'une colonne valide soit choisie.

```csharp
// Côté UI (WPF par exemple) :
joueurReel.DemanderColonne = () => colonneSelectionnee; // variable mise à jour par un clic
```

### Méthodes héritées utilisées

#### `JouerCoup(Plateau plateau)`
Boucle en appelant `DemanderColonne()` jusqu'à obtenir une colonne valide ou que `aAbandonne` devienne `true`.  
Le pion est posé automatiquement via `plateau.PlacerPion()`.

> Le délégué `DemanderColonne` **doit** être branché avant d'appeler cette méthode, sinon elle retourne immédiatement (colonne -1 est invalide) sans poser de pion.

---

## 5. Chrono

**Rôle** : Décompte le temps alloué à chaque tour. Utilisé uniquement si `Configuration.ChronoActif` est `true`. `Partie` ne l'instancie pas sinon.

### Constructeur

```csharp
Chrono chrono = new Chrono(dureeInitiale: 30); // 30 secondes
```

### Propriété

| Propriété | Type | Description |
|---|---|---|
| `DureeRestante` | `int` | Secondes restantes, mis à jour en temps réel |

### Méthodes

#### `Lancer()`
Démarre le décompte seconde par seconde dans un thread dédié.  
À appeler au début de chaque tour.

```csharp
chrono.Reset();   // toujours réinitialiser avant de lancer
chrono.Lancer();
```

#### `Stopper()`
Arrête le décompte et libère le timer interne.  
À appeler dès que le joueur a validé son coup.

```csharp
chrono.Stopper();
```

#### `Reset()`
Remet `DureeRestante` à la valeur initiale.  
À appeler avant `Lancer()` à chaque nouveau tour.

```csharp
chrono.Reset();
```

#### `EstEcoule() → bool`
Retourne `true` si `DureeRestante <= 0`.  
Quand `true`, `Partie` interrompt la saisie et place un pion aléatoire.

```csharp
if (chrono.EstEcoule())
    // temps écoulé
```

> **Usage typique dans `Partie`** : `Reset()` → `Lancer()` → attendre le coup → `Stopper()` → vérifier `EstEcoule()`.

---

## 6. Partie

**Rôle** : Chef d'orchestre du jeu. Coordonne le plateau, les joueurs et le chrono. Gère la succession des manches et la persistance des scores.

### Constructeur

```csharp
Partie partie = new Partie(config);
```

### Délégués UI — à brancher avant `BoucleDeJeu()`

| Délégué | Signature | Rôle |
|---|---|---|
| `DemanderRejouer` | `Func<bool>` | Demande si les joueurs veulent une nouvelle manche |
| `DemanderSauvegarde` | `Func<bool>` | Demande si la partie doit être sauvegardée à la fermeture |
| `NotifierFinManche` | `Action<int>` | Notifie l'UI de la fin d'une manche (-1 = nul, 0 ou 1 = index gagnant) |
| `SauvegarderPartie` | `Action?` | Déclenche la sauvegarde (branché par `GestionnaireSauvegarde`) |

```csharp
partie.DemanderRejouer   = () => /* afficher une boîte de dialogue */ true;
partie.NotifierFinManche = idx => /* mettre à jour l'affichage */ ;
partie.SauvegarderPartie = () => gestionnaire.Sauvegarder(partie, "slot1");
```

### Propriétés (lecture seule)

| Propriété | Type | Description |
|---|---|---|
| `Joueurs` | `Joueur[]` | Les deux joueurs de la session |
| `LePlateau` | `Plateau` | Le plateau de jeu courant |
| `VeutQuitter` | `bool` | `true` si l'utilisateur a demandé à quitter |
| `DoitSauvegarder` | `bool` | `true` si une sauvegarde a été confirmée |
| `IndexJoueurCourant` | `int` | Index (0 ou 1) du joueur dont c'est le tour |

### Méthodes

#### `LancerSession()`
Instancie le plateau et les joueurs selon la configuration. À appeler **une seule fois** avant `BoucleDeJeu()`.

```csharp
partie.LancerSession();
// Brancher les délégués DemanderColonne sur les JoueurReel :
((JoueurReel)partie.Joueurs[0]).DemanderColonne = () => colonneJ1;
((JoueurReel)partie.Joueurs[1]).DemanderColonne = () => colonneJ2;
```

#### `BoucleDeJeu()`
Lance la boucle principale (bloquante). Gère tour par tour : chrono, coup, détection victoire/nul/abandon, alternance des joueurs.  
S'arrête quand `VeutQuitter` devient `true`.

```csharp
Task.Run(() => partie.BoucleDeJeu()); // sur un thread séparé pour ne pas bloquer l'UI
```

#### `FinirManche(int indexGagnant)`
Clôture une manche : ajoute un point au gagnant et appelle `NotifierFinManche`.  
Passer `-1` pour un match nul.

> Appelée automatiquement par `BoucleDeJeu()`. Peut aussi être appelée manuellement si besoin.

#### `Rejouer()`
Vide le plateau et remet l'état des joueurs à zéro sans toucher aux scores.  
Appelée automatiquement par `BoucleDeJeu()` si `DemanderRejouer()` retourne `true`.

#### `QuitterPartie()`
Arrête proprement la session. Appelle `DemanderSauvegarde()` et déclenche la sauvegarde si confirmé.

```csharp
// Branché sur un bouton "Quitter" dans l'UI :
partie.QuitterPartie();
```

#### `RestaurerIndexJoueur(int index)`
Usage réservé à `GestionnaireSauvegarde`. Restaure le joueur courant après un chargement.

---

## 7. GestionnaireSauvegarde

**Rôle** : Assure la persistance d'une session de jeu. Sérialise l'état complet d'une `Partie` en JSON et le restaure.

> Utilise des DTOs internes car `Partie` contient des délégués et des classes abstraites non sérialisables directement par `System.Text.Json`.

### Constructeur

```csharp
GestionnaireSauvegarde gestionnaire = new GestionnaireSauvegarde();
```

### Propriétés (lecture seule)

| Propriété | Type | Description |
|---|---|---|
| `NomSauvegarde` | `string` | Nom (sans extension) de la dernière sauvegarde |
| `Sauvegarde` | `Partie?` | Référence vers la dernière `Partie` traitée |

### Méthodes

#### `Sauvegarder(Partie sessionActuelle, string nomSauvegarde)`
Extrait l'état de la partie, le sérialise en JSON et écrit le fichier `nomSauvegarde.json` dans le répertoire courant.

```csharp
gestionnaire.Sauvegarder(partie, "slot1");
// Crée le fichier "slot1.json"
```

#### `Charger(string fichier) → Partie`
Lit le fichier JSON, désérialise l'état et retourne une `Partie` prête à reprendre.  
**Les délégués UI doivent être rebanchés après le chargement** (ils ne sont pas sérialisables).

```csharp
Partie partie = gestionnaire.Charger("slot1.json");

// Rebrancher les délégués :
partie.DemanderRejouer = () => ...;
partie.NotifierFinManche = idx => ...;
((JoueurReel)partie.Joueurs[0]).DemanderColonne = () => colonneJ1;

// Reprendre la partie :
Task.Run(() => partie.BoucleDeJeu());
```

**Exceptions levées :**
- `FileNotFoundException` — si le fichier n'existe pas
- `InvalidDataException` — si le JSON est invalide ou corrompu
- `IOException` — si le fichier est inaccessible en lecture

---

## 8. Exemple d'utilisation complète

```csharp
// 1. Configurer la partie
Configuration config = new Configuration(
    nbLignes: 6, nbColonnes: 7, nbAligner: 4,
    tempsLimiteParTour: 30, chronoActif: true, difficulteIA: 2);

if (!config.ValiderParametres())
    return; // paramètres incohérents

// 2. Créer et préparer la partie
Partie partie = new Partie(config);

// 3. Brancher les délégués UI
partie.DemanderRejouer   = () => afficherDialogueRejouer();
partie.NotifierFinManche = idx => mettreAJourAffichage(idx);
partie.DemanderSauvegarde = () => afficherDialogueSauvegarde();

GestionnaireSauvegarde gestionnaire = new GestionnaireSauvegarde();
partie.SauvegarderPartie = () => gestionnaire.Sauvegarder(partie, "slot1");

// 4. Initialiser les joueurs
partie.LancerSession();
((JoueurReel)partie.Joueurs[0]).DemanderColonne = () => colonneSelectionneeJ1;
((JoueurReel)partie.Joueurs[1]).DemanderColonne = () => colonneSelectionneeJ2;

// 5. Lancer la boucle de jeu (sur un thread séparé pour ne pas bloquer l'UI)
Task.Run(() => partie.BoucleDeJeu());

// --- Plus tard : quitter ---
// Branché sur un bouton "Quitter"
partie.QuitterPartie();

// --- Ou : charger une sauvegarde ---
Partie partieSauvegardee = gestionnaire.Charger("slot1.json");
partieSauvegardee.DemanderRejouer   = () => afficherDialogueRejouer();
partieSauvegardee.NotifierFinManche = idx => mettreAJourAffichage(idx);
((JoueurReel)partieSauvegardee.Joueurs[0]).DemanderColonne = () => colonneSelectionneeJ1;
Task.Run(() => partieSauvegardee.BoucleDeJeu());
```
