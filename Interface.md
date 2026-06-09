# Documentation de l'interface — Puissance 4

Ce document décrit chaque fichier du projet `InterfacePuissance4` : son rôle, sa structure XAML et la logique de son code-behind C#.

---

## Architecture générale

L'interface est une application WPF (.NET 10, Windows). Elle s'appuie sur le projet `BackEndPuissance4` pour toute la logique métier (plateau, joueurs, partie, IA, sauvegarde). La navigation entre fenêtres est linéaire et sans frame : chaque écran ouvre la fenêtre suivante via `WindowHelper.OpenWindow` puis se ferme.

```
MenuPrincipal
 ├── Nouvelle partie → SelectionMode → ParametresPartie → FenetreJeu
 ├── Reprendre       → FenetreJeu  (chargement slot1.json)
 └── Options         → Option1 → Option2 → Option3 → MenuPrincipal
```

Les données partagées entre fenêtres transitent exclusivement par la classe statique `UiState`.

---

## Fichiers transverses (pas de XAML associé)

### `UiState.cs`

Classe statique qui sert de **bus d'état global** entre toutes les fenêtres. Toutes les propriétés sont `static`, donc accessibles depuis n'importe quel endroit sans injection.

| Propriété | Type | Rôle |
|---|---|---|
| `ModeJeu` | `string` | `"JvsJ"` ou `"JvsIA"` |
| `TailleTexte` | `int` | Taille de police en pt (12–24), appliquée immédiatement via `FontSizeBase` |
| `ContrasteEleve` | `bool` | Active/désactive le thème haute visibilité |
| `CouleurJoueur1/2` | `string` | Nom de couleur (`"Rouge"`, `"Cyan"`, etc.) |
| `FormeJeton` | `string` | `"Cercle"`, `"Losange"` ou `"Carre"` |
| `Theme` | `string` | `"Clair"`, `"Sombre"`, `"Retro"` ou `"ContrasteEleve"` |
| `RappelPausesActif` | `bool` | Active les rappels de pause dans `FenetreJeu` |
| `DureePauseMinutes` | `int` | Intervalle entre rappels (5–120 min) |
| `AfficherRegles` | `bool` | Affiche l'overlay règles au démarrage d'une partie |
| `AfficherTutoriel` | `bool` | Affiche l'overlay tutoriel au démarrage |
| `EstReprise` | `bool` | `true` quand on charge une sauvegarde ; désactive les overlays intro |
| `ConfigurationPartie` | `Configuration?` | Paramètres de la partie en cours |
| `PartieCourante` | `Partie?` | Instance de la partie active transmise à `FenetreJeu` |
| `Player1Color` / `Player2Color` | `Brush` | Couleurs résolues depuis les ressources WPF |

**Méthodes importantes :**

- `InitializeTheme()` — appelée au démarrage, applique le thème et la taille de police par défaut.
- `SetThemeResources()` — réécrit les 8 ressources de couleur (`BackgroundColor`, `SurfaceColor`, `AccentColor`, etc.) selon le thème actif.
- `ApplyFontSize()` — écrit `FontSizeBase` dans `Application.Current.Resources`.
- `RefreshAllWindowsUI()` — invalide l'arbre visuel de toutes les fenêtres ouvertes pour forcer le rechargement des ressources dynamiques.
- `GetColorForPlayer(int)` — convertit le nom de couleur en `Color` WPF.

---

### `WindowHelper.cs`

Utilitaire statique qui ouvre une fenêtre cible à la même position que la fenêtre source, puis ferme la source si demandé.

```csharp
WindowHelper.OpenWindow(this, new SelectionMode(), fermerSource: true);
```

Utilisé partout dans l'application pour la navigation. Préserve la position et l'état maximisé de la fenêtre courante.

---

## `App.xaml` / `App.xaml.cs`

### `App.xaml`

Point d'entrée de l'application. Déclare les **ressources globales** réutilisées par toutes les fenêtres via `{StaticResource}` ou `{DynamicResource}`.

**Ressources déclarées :**

| Clé | Type | Description |
|---|---|---|
| `FontSizeBase` | `Double` | Taille de police globale (défaut 16 pt) |
| `BackgroundColor` | `SolidColorBrush` | Fond de fenêtre |
| `SurfaceColor` | `SolidColorBrush` | Fond des cartes et panneaux |
| `AccentColor` | `SolidColorBrush` | Couleur principale des boutons et éléments actifs |
| `AccentSecondary` | `SolidColorBrush` | Variante plus claire de l'accent |
| `TextPrimary` | `SolidColorBrush` | Texte principal |
| `TextSecondary` | `SolidColorBrush` | Texte secondaire (sous-titres, labels) |
| `Player1Color` | `SolidColorBrush` | Rouge par défaut, modifiable via les options |
| `Player2Color` | `SolidColorBrush` | Jaune/orange par défaut |
| `SuccessColor` | `SolidColorBrush` | Vert (#4CAF50) |
| `SelectionBrush` | `SolidColorBrush` | Bleu clair pour les bordures de sélection |

**Styles globaux déclarés :**

- `PrimaryButton` — bouton plein accent, coins arrondis (8px), états hover/pressed/disabled.
- `SecondaryButton` — bouton transparent avec bordure, mêmes états.
- `GhostButton` — bouton totalement transparent, sans bordure, pour les actions secondaires.
- `Title` — `TextBlock` taille 36, poids Black.
- `Subtitle` — `TextBlock` taille `FontSizeBase`, couleur `TextSecondary`.
- `Card` — `Border` blanc arrondi (12px) avec ombre portée légère.
- Style implicite `Window` — applique `BackgroundColor` et police `Segoe UI` à toutes les fenêtres.

### `App.xaml.cs`

Code-behind vide (classe partielle héritant de `Application`). Tout est géré dans `UiState`.

---

## `MenuPrincipal.xaml` / `MenuPrincipal.xaml.cs`

### Rôle

Écran d'accueil de l'application. Premier écran affiché au lancement (`StartupUri` dans `App.xaml`).

### Structure XAML

`StackPanel` centré avec 4 boutons empilés verticalement :
- **Nouvelle partie** (`PrimaryButton`) — démarre le flux de création
- **Reprendre une partie** (`SecondaryButton`) — chargé uniquement si `slot1.json` existe
- **Options** (`SecondaryButton`) — accès aux 3 pages d'options
- **Quitter** (`GhostButton`) — ferme l'application

### Code-behind (`MenuPrincipal.xaml.cs`)

**Constructeur :**
- Appelle `UiState.InitializeTheme()` pour appliquer le thème au démarrage.
- Vérifie `File.Exists("slot1.json")` : si le fichier n'existe pas, `BtnReprendre` est désactivé (`IsEnabled = false`, `Opacity = 0.4`).

**Handlers :**

- `BtnNouvellePartie_Click` → ouvre `SelectionMode`.
- `BtnReprendre_Click` → charge `slot1.json` via `GestionnaireSauvegarde.Charger()`, peuple `UiState` (`ModeJeu`, `ConfigurationPartie`, `PartieCourante`, `EstReprise = true`), puis ouvre `FenetreJeu`. En cas d'erreur, affiche une `MessageBox`.
- `BtnOptions_Click` → ouvre `Option1`.
- `BtnQuitter_Click` → `Application.Current.Shutdown()`.

---

## `SelectionMode.xaml` / `SelectionMode.xaml.cs`

### Rôle

Permet au joueur de choisir entre **Joueur VS Joueur** ou **Joueur VS IA** avant de configurer la partie.

### Structure XAML

`Grid` en 3 lignes (header / corps / footer) :

- **Header** : bouton `← Menu` (GhostButton) + label `"MODE DE JEU"`.
- **Corps** : deux cartes (`Border`) cliquables côte à côte verticalement :
  - `BorderJvJ` — Joueur VS Joueur, bordure de sélection active par défaut.
  - `BorderJvIA` — Joueur VS IA, bordure secondaire par défaut.
  - Chaque carte contient une icône colorée et un label.
- **Footer** : bouton `Suivant` (PrimaryButton) + bouton `Retour au Menu Principal` (SecondaryButton).

### Code-behind (`SelectionMode.xaml.cs`)

**Champ :** `modeSelectionne` (0 = JvJ, 1 = JvIA), initialisé à 0.

**`UpdateSelection()`** — met à jour les bordures des deux cartes (`SelectionBrush` épaisseur 3 pour la sélectionnée, `TextSecondary` épaisseur 1 pour l'autre).

**Handlers :**
- `BorderJvJ_MouseLeftButtonDown` → `modeSelectionne = 0` + `UpdateSelection()`.
- `BorderJvIA_MouseLeftButtonDown` → `modeSelectionne = 1` + `UpdateSelection()`.
- `BtnSuivant_Click` → écrit `UiState.ModeJeu` (`"JvsJ"` ou `"JvsIA"`), ouvre `ParametresPartie`.
- `BtnMenu_Click` / `BtnRetour_Click` → retour au `MenuPrincipal`.

---

## `ParametresPartie.xaml` / `ParametresPartie.xaml.cs`

### Rôle

Permet de régler les paramètres de la partie (taille de grille, nombre de pièces à aligner, temps par tour, difficulté de l'IA) puis de lancer la partie.

### Structure XAML

`Grid` en 3 lignes (header / corps scrollable / footer) :

- **Header** : bouton `← Menu` + label `"PARAMÈTRES"`.
- **Corps** (`ScrollViewer`) :
  - `PanelDifficulte` — visible uniquement en mode JvsIA ; 4 boutons `DiffBtn` (Facile, Normal, Difficile, Expert).
  - 4 lignes de `Grid` (3 colonnes : label, `Slider`, valeur affichée) pour :
    - Colonnes (6–14, défaut 7)
    - Lignes (6–14, défaut 6)
    - Pièces à aligner (3–6, défaut 4)
    - Temps par tour (0–120 s, défaut 0 = ∞)
- **Footer** : bouton `JOUER` (PrimaryButton) + bouton `Précédent` (SecondaryButton).

**Style local `DiffBtn`** — bouton arrondi (6px) sans bordure, fond `SurfaceColor`, piloté par le code-behind pour l'état sélectionné.

### Code-behind (`ParametresPartie.xaml.cs`)

**Champ :** `difficulteSelectee` (string, défaut `"Normal"`).

**Constructeur :**
- Cache `PanelDifficulte` si le mode est JvsJ.
- Initialise les labels des sliders (`LblColonnes`, `LblLignes`, etc.).
- Appelle `UpdateDifficulte(BtnNormal)` pour surligner Normal par défaut.

**`UpdateDifficulte(sender)`** — remet tous les fonds de boutons difficulté à `SurfaceColor`, puis colore le bouton cliqué avec `SelectionBrush`.

**Handlers de sliders** — mettent à jour les labels texte en temps réel. Le slider Temps affiche `"∞"` si la valeur est 0.

**`BtnJouer_Click`** :
1. Lit les valeurs des 4 sliders.
2. Calcule `chronoActif` (temps > 0) et `tempsValide` (1 si chrono désactivé).
3. Convertit `difficulteSelectee` en entier (1–4).
4. Crée `Configuration` avec `TypeJoueur1 = Humain` et `TypeJoueur2` selon le mode.
5. Appelle `config.ValiderParametres()` — affiche une `MessageBox` si incohérent.
6. Crée `Partie`, appelle `LancerSession()`, stocke dans `UiState`.
7. Ouvre `FenetreJeu`.

---

## `FenetreJeu.xaml` / `FenetreJeu.xaml.cs`

### Rôle

Fenêtre principale du jeu. Affiche la grille de jeu, les scores, le chrono et gère toute l'interaction pendant une partie.

### Structure XAML

`Grid` racine contenant **deux couches** empilées :

**Couche 1 — Layout principal :**

`Grid` à 2 colonnes :

- **Colonne 0 — zone de jeu** (3 lignes) :
  - `Header` : indicateur du joueur courant (`EllipseTourJoueur` + `TxtTourJoueur`).
  - `PanelFleches` (`UniformGrid`) : boutons ▼ générés dynamiquement, un par colonne.
  - `GrilleJeu` (`UniformGrid`) : cellules générées dynamiquement (cercles/carrés/losanges selon les options).

- **Colonne 1 — panneau latéral** (220px) :
  - Card `TEMPS` : affiche `TxtTemps` (décompte en secondes ou `"∞"`).
  - Card `CardJoueur1` : ellipse couleur + nom + score `TxtScoreJ1`.
  - Card `CardJoueur2` : idem pour le joueur 2.
  - Bouton `Sauvegarder et quitter` (SecondaryButton).
  - Bouton `Abandonner` (style rouge personnalisé).

**Couche 2 — 6 overlays** (fond semi-transparent `#AA000000`, `Visibility="Collapsed"` par défaut) :

| Nom | Déclencheur | Contenu |
|---|---|---|
| `OverlayRegles` | Début de partie (si `AfficherRegles`) | Nombre de jetons à aligner, temps par tour, checkbox "Ne plus afficher" |
| `OverlayTutoriel` | Après les règles (si `AfficherTutoriel`) | Explication des contrôles clavier et souris |
| `OverlayPause` | Timer de pause (si `RappelPausesActif`) | Message de pause, bouton "Compris" |
| `OverlayFinPartie` | Fin de manche | Titre (Victoire/Défaite/Match nul), sous-titre, boutons Rejouer/Quitter |
| `OverlaySauvegarder` | Clic "Sauvegarder" ou touche Échap | Confirmation de sauvegarde et quitter |
| `OverlayAbandonner` | Clic "Abandonner" | Confirmation d'abandon de manche |

### Code-behind (`FenetreJeu.xaml.cs`)

#### Variables de classe

| Variable | Rôle |
|---|---|
| `_partie` | Référence à la `Partie` active (issue de `UiState.PartieCourante`) |
| `_colonneSelectionnee` | Colonne en surbrillance (navigation clavier) |
| `_colonneEnAttente` | `volatile int` lu par `DemanderColonne` du `JoueurReel` |
| `_boutonsFleches` | Liste des boutons ▼ pour la mise en surbrillance |
| `_jeuEnCours` | Empêche les mises à jour UI quand le jeu est en pause |
| `_cellules` | Tableau 2D des `Shape` de la grille pour le rendu |
| `_chronoRestant` | Décompte affiché dans `TxtTemps` |
| `_previousNumTour` | Détecte un changement de tour pour réinitialiser le chrono UI |
| `_rejouerEvent` | `ManualResetEventSlim` qui bloque `DemanderRejouer` jusqu'au clic du joueur |
| `_userVeutRejouer` | Résultat retourné par `DemanderRejouer` |
| `_brushJ1` / `_brushJ2` | Brosses des couleurs joueurs (évite des allocations répétées) |

#### Constructeur

1. Récupère `_partie` depuis `UiState.PartieCourante` (ferme si null).
2. **Branche les délégués de `Partie`** :
   - `NotifierFinManche` → `Dispatcher.Invoke(() => AfficherFinPartie(indexGagnant))`.
   - `DemanderRejouer` → bloque sur `_rejouerEvent`, retourne `_userVeutRejouer`.
   - `DemanderSauvegarde` → retourne `false` (la sauvegarde est gérée manuellement).
   - `SauvegarderPartie` → `GestionnaireSauvegarde().Sauvegarder(_partie, "slot1")`.
3. **Branche `DemanderColonne`** sur chaque `JoueurReel` : dort 50 ms, lit et remet à zéro `_colonneEnAttente`.
4. Appelle `InitialiserGrille()` et `InitialiserInfoJoueurs()`.
5. Démarre un `DispatcherTimer` à 150 ms qui appelle `MettreAJourGrille()` et `MettreAJourTour()`.
6. Affiche les overlays d'introduction (règles → tutoriel → démarrage direct) sauf si `UiState.EstReprise`.
7. Lance le timer de rappel de pauses si `UiState.RappelPausesActif`.

#### `InitialiserGrille()`

- Définit `Rows` et `Columns` des deux `UniformGrid`.
- Crée les boutons ▼ dynamiquement et les ajoute à `PanelFleches`.
- Crée les `Shape` (cercle, carré ou losange selon `UiState.FormeJeton`) et les ajoute à `GrilleJeu`.
- Appelle `AjusterTailleMinimale()` pour calculer la taille minimale de fenêtre selon la grille.

#### `InitialiserInfoJoueurs()`

- Récupère les couleurs joueurs (`UiState.Player1Color/2`).
- Affiche le nom IA avec sa difficulté si mode JvsIA.
- Si chrono actif, initialise `_chronoRestant` et lance un `DispatcherTimer` à 1 s pour décrémenter `TxtTemps`.

#### `MettreAJourGrille()`

Parcourt `_partie.LePlateau.Grille` et met à jour la `Fill` de chaque `Shape` :
- 0 → `BrushVide` (bleu foncé `#2A2A4A`)
- 1 → `_brushJ1`
- 2 → `_brushJ2`

#### `MettreAJourTour()`

- Actualise `TxtTourJoueur` et `EllipseTourJoueur`.
- Met en valeur la carte du joueur actif (bordure accent) et efface l'autre.
- Si le numéro de tour a changé (`_partie.NumTour != _previousNumTour`), réinitialise le décompte du chrono UI.

#### `DemarrerJeu()`

Lance `_partie.BoucleDeJeu()` sur un `Task.Run` (thread de fond), puis place `_jeuEnCours = true`.

#### `AfficherFinPartie(int indexGagnant)`

Affiche `OverlayFinPartie` avec le titre adapté (Victoire/Défaite/Match nul), met à jour les scores, appelle `MettreAJourGrille()`.

#### Gestion des overlays et handlers

| Handler | Action |
|---|---|
| `BtnAccordRegles_Click` | Coche optionnellement `AfficherRegles = false`, enchaîne vers overlay tutoriel |
| `BtnComprisTutoriel_Click` | Coche optionnellement `AfficherTutoriel = false`, appelle `DemarrerJeu()` |
| `BtnComprisPause_Click` | Cache l'overlay, redémarre le timer de pause |
| `BtnRejouer_Click` | Cache `OverlayFinPartie`, `_userVeutRejouer = true`, débloque `_rejouerEvent` |
| `BtnQuitterFinPartie_Click` | `_userVeutRejouer = false`, débloque `_rejouerEvent`, ouvre `MenuPrincipal`, ferme |
| `BtnOuiSauvegarder_Click` | Sauvegarde via `GestionnaireSauvegarde`, ouvre `MenuPrincipal`, ferme |
| `BtnNonSauvegarder_Click` | Cache `OverlaySauvegarder` (reprend la partie) |
| `BtnOuiAbandonner_Click` | Appelle `Abandonner()` sur le joueur courant, cache l'overlay |
| `BtnNonAbandonner_Click` | Cache `OverlayAbandonner` |
| `BtnFleche_Click` | Lit le `Tag` (index colonne) du bouton, affecte `_colonneEnAttente` |
| `Window_KeyDown` | ← → : navigation colonne + surbrillance ; Entrée/Espace : pose ; Échap : overlay sauvegarder |

#### `OnClosing`

Positionne `_userVeutRejouer = false` et débloque `_rejouerEvent` pour éviter de laisser le thread de jeu bloqué sur `DemanderRejouer` quand la fenêtre se ferme.

---

## `FinPartie.xaml` / `FinPartie.xaml.cs`

### Rôle

Fenêtre de fin de partie **ancienne version**, remplacée par les overlays intégrés dans `FenetreJeu`. Elle n'est plus utilisée dans le flux principal mais reste présente dans le projet.

### Structure XAML

`Grid` simple avec un `StackPanel` centré contenant deux boutons : **Rejouer** et **Quitter**.

### Code-behind

- `BtnRejouer_Click` → ouvre `ParametresPartie`.
- `BtnQuitter_Click` → ouvre `MenuPrincipal`.

---

## `Option1.xaml` / `Option1.xaml.cs`

### Rôle

Page 1/3 des options. Gère l'**accessibilité** (taille du texte, contraste élevé) et la **personnalisation visuelle** (couleurs des joueurs, forme des jetons).

### Structure XAML

`Grid` en 3 lignes (header / ScrollViewer / footer) :

- **Section ACCESSIBILITÉ** :
  - `SliderTailleTexte` (12–24 pt) + label `TxtTailleValue`.
  - `CheckContraste` — active le thème haute visibilité.
- **Section PERSONNALISATION** :
  - Couleur Joueur 1 : 4 swatches `Border` cliquables (Rouge, Cyan, Vert, Gris).
  - Couleur Joueur 2 : 4 swatches `Border` cliquables (Jaune, Violet, Orange, Rose).
  - Forme des jetons : 3 swatches `Border` (cercle, losange à 45°, carré).
- **Footer** : boutons `← Retour` (SecondaryButton) et `Suivant →` (PrimaryButton).

### Code-behind (`Option1.xaml.cs`)

**`InitializeValues()`** — synchronise les contrôles avec les valeurs courantes de `UiState`.

**`UpdateCouleurBorders()`** — parcourt les 8 swatches de couleur et applique une bordure épaisse (`SelectionBorderBrush`, 3px) à celui qui correspond à la couleur actuellement choisie dans `UiState`.

**`UpdateFormeBorders()`** — même logique pour les 3 swatches de forme (toujours bordure blanche car fond `AccentColor`).

**`ApplyColorPreview(int)`** — écrit directement `Player1Color` ou `Player2Color` dans `Application.Current.Resources` pour que la couleur soit reflétée en temps réel dans toutes les fenêtres ouvertes.

**Handlers :** chaque swatch déclenche `SetCouleurJ1/J2(string)` ou `SetFormeJeton(string)` qui mettent à jour `UiState` et rafraîchissent les bordures.

---

## `Option2.xaml` / `Option2.xaml.cs`

### Rôle

Page 2/3 des options. Gère le **bien-être** (rappel de pauses) et le **thème** de l'interface.

### Structure XAML

`Grid` en 3 lignes (header / ScrollViewer / footer) :

- **Section BIEN-ÊTRE** :
  - `CheckRappelPauses` — active/désactive les rappels.
  - `PanelDureePause` (masqué par défaut) : `SliderDureePause` (5–120 min, pas de 5) + label `TxtDureeValue`.
- **Section THÈME** :
  - 4 cartes `Border` cliquables, chacune avec une couleur de fond représentant le thème : `ThemeClair` (#F5F5FA), `ThemeSombre` (#1A1A2E), `ThemeRetro` (#FFD700), `ThemeContraste` (noir/jaune).
- **Footer** : `← Précédent` (SecondaryButton) et `Suivant →` (PrimaryButton).

### Code-behind (`Option2.xaml.cs`)

**`InitializeValues()`** — initialise `CheckRappelPauses`, `SliderDureePause`, la visibilité de `PanelDureePause`, et appelle `UpdateThemeBorders()`.

**`CheckRappelPauses_Changed`** — met à jour `UiState.RappelPausesActif` et affiche/masque `PanelDureePause`.

**`Theme_Click(sender)`** — identifie la carte cliquée par comparaison de référence (`bordure == ThemeClair` etc.), écrit `UiState.Theme`, appelle `UpdateThemeBorders()`. Le setter de `UiState.Theme` appelle automatiquement `SetThemeResources()` et `RefreshAllWindowsUI()`.

**`UpdateThemeBorders()`** — applique `SelectionBrush` (épaisseur 3) à la carte du thème actif, `TextSecondary` aux autres.

---

## `Option3.xaml` / `Option3.xaml.cs`

### Rôle

Page 3/3 des options. Affiche uniquement la liste des **raccourcis clavier** (lecture seule). Aucun état à sauvegarder.

### Structure XAML

`Grid` en 3 lignes (header / corps / footer) :

- **Corps** : carte `Card` listant 3 raccourcis (chaque ligne = `Grid` 2 colonnes : description + touche en `AccentColor`) séparés par des `Separator` :
  - `← →` — Parcourir les colonnes
  - `↵ ou Espace` — Poser une pièce
  - `Échap` — Sauvegarder et quitter
- **Footer** : `← Précédent` (SecondaryButton) et `Fermer` (PrimaryButton).

### Code-behind (`Option3.xaml.cs`)

- `BtnPrecedent_Click` → ouvre `Option2`.
- `BtnSauvegarderFermer_Click` → ouvre `MenuPrincipal`.

Aucune logique supplémentaire : cette page est entièrement déclarative.

---

## Flux de navigation complet

```
Démarrage
  └── MenuPrincipal
        ├── [Nouvelle partie]
        │     └── SelectionMode
        │           └── [Suivant]
        │                 └── ParametresPartie
        │                       └── [JOUER] → FenetreJeu
        │                                         ├── [Rejouer]   → (boucle interne)
        │                                         ├── [Quitter]   → MenuPrincipal
        │                                         └── [Sauvegarder] → MenuPrincipal
        │
        ├── [Reprendre] → FenetreJeu (depuis slot1.json)
        │
        └── [Options]
              └── Option1 → Option2 → Option3 → MenuPrincipal
```
