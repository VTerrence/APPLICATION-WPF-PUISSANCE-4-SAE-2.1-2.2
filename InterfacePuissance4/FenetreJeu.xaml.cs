using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using BackEndPuissance4;

namespace InterfacePuissance4
{
    public partial class FenetreJeu : Window
    {
        // ── Variables de classe ──────────────────────────────────────────────
        private Partie _partie = null!;
        private int _colonneSelectionnee = 0;
        private volatile int _colonneEnAttente = -1;
        private readonly List<Button> _boutonsFleches = new();
        private bool _jeuEnCours = false;
        private Ellipse[,] _cellules = new Ellipse[0, 0];
        private int _nbLignes;
        private int _nbColonnes;

        // Chrono UI (indépendant du Chrono interne à Partie)
        private int _chronoRestant = 0;
        private int _previousJoueurIndex = -1;
        private int _previousNumTour = -1;
        private DispatcherTimer? _timerChrono;
        private DispatcherTimer? _timerPause;

        // Synchronisation rejouer : DemanderRejouer bloque sur cet événement
        // jusqu'à ce que l'utilisateur clique "Rejouer" ou "Quitter".
        private readonly ManualResetEventSlim _rejouerEvent = new(false);
        private bool _userVeutRejouer = false;

        // Brush partagés pour éviter des allocations répétées dans la boucle de rendu
        private Brush _brushJ1 = Brushes.Red;
        private Brush _brushJ2 = Brushes.Orange;
        private static readonly SolidColorBrush BrushVide =
            new(Color.FromRgb(0x2A, 0x2A, 0x4A));

        // ── Constructeur ─────────────────────────────────────────────────────
        public FenetreJeu()
        {
            InitializeComponent();

            if (UiState.PartieCourante == null)
            {
                MessageBox.Show("Aucune partie active.", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Dispatcher.BeginInvoke(Close);
                return;
            }

            _partie = UiState.PartieCourante;

            // Délégués de la Partie
            _partie.NotifierFinManche = idx =>
                Dispatcher.Invoke(() => AfficherFinPartie(idx));

            _partie.DemanderRejouer = () =>
            {
                _rejouerEvent.Wait();
                _rejouerEvent.Reset();
                return _userVeutRejouer;
            };

            _partie.DemanderSauvegarde = () => false;
            _partie.SauvegarderPartie = () =>
                new GestionnaireSauvegarde().Sauvegarder(_partie, "slot1");

            // DemanderColonne pour chaque JoueurReel
            foreach (var joueur in _partie.Joueurs)
            {
                if (joueur is JoueurReel jr)
                {
                    jr.DemanderColonne = () =>
                    {
                        Thread.Sleep(50); // évite le busy-spin
                        int col = _colonneEnAttente;
                        _colonneEnAttente = -1;
                        return col;
                    };
                }
            }

            InitialiserGrille();
            InitialiserInfoJoueurs();

            // Timer de polling UI (150 ms) : met à jour la grille et l'indicateur de tour
            var updateTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            updateTimer.Tick += (s, e) =>
            {
                if (!_jeuEnCours) return;
                MettreAJourGrille();
                MettreAJourTour();
            };
            updateTimer.Start();

            // Overlays d'introduction
            if (UiState.AfficherRegles)
            {
                TxtReglesAligner.Text = _partie.LePlateau.Config.NbAligner.ToString();
                TxtReglesTemps.Text = _partie.LePlateau.Config.ChronoActif
                    ? _partie.LePlateau.Config.TempsLimiteParTour + "s"
                    : "∞";
                OverlayRegles.Visibility = Visibility.Visible;
            }
            else if (UiState.AfficherTutoriel)
            {
                OverlayTutoriel.Visibility = Visibility.Visible;
            }
            else
            {
                DemarrerJeu();
            }

            // Rappel de pause
            if (UiState.RappelPausesActif)
            {
                _timerPause = new DispatcherTimer
                    { Interval = TimeSpan.FromMinutes(UiState.DureePauseMinutes) };
                _timerPause.Tick += (s, e) =>
                {
                    OverlayPause.Visibility = Visibility.Visible;
                    _timerPause.Stop();
                };
                _timerPause.Start();
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Débloque DemanderRejouer si la boucle de jeu attend une décision
            _userVeutRejouer = false;
            _rejouerEvent.Set();
            base.OnClosing(e);
        }

        // ── Initialisation ───────────────────────────────────────────────────
        private void InitialiserGrille()
        {
            _nbLignes   = _partie.LePlateau.Config.NbLignes;
            _nbColonnes = _partie.LePlateau.Config.NbColonnes;

            GrilleJeu.Rows    = _nbLignes;
            GrilleJeu.Columns = _nbColonnes;
            PanelFleches.Columns = _nbColonnes;
            _cellules = new Ellipse[_nbLignes, _nbColonnes];

            var accentBrush = (Brush)FindResource("AccentColor");

            for (int c = 0; c < _nbColonnes; c++)
            {
                var btn = new Button
                {
                    Content         = "▼",
                    Height          = 36,
                    Margin          = new Thickness(3),
                    Background      = accentBrush,
                    Foreground      = Brushes.White,
                    BorderThickness = new Thickness(0),
                    Tag             = c
                };
                btn.Click += BtnFleche_Click;
                _boutonsFleches.Add(btn);
                PanelFleches.Children.Add(btn);
            }

            for (int l = 0; l < _nbLignes; l++)
            {
                for (int c = 0; c < _nbColonnes; c++)
                {
                    var ellipse = new Ellipse
                    {
                        Width  = 36,
                        Height = 36,
                        Margin = new Thickness(3),
                        Fill   = BrushVide
                    };
                    _cellules[l, c] = ellipse;
                    GrilleJeu.Children.Add(ellipse);
                }
            }

            AjusterTailleMinimale();
        }

        // Taille minimale = sidebar (220) + zone jeu calculée selon la grille
        private void AjusterTailleMinimale()
        {
            const double cellSize    = 42;  // 36px + 3px margin * 2
            const double gridPadding = 32;  // BorderGrille margin 8*2 + GrilleJeu margin 8*2
            const double arrowRow    = 44;  // bouton 36 + marges
            const double headerRow   = 46;  // header du tour
            const double sidebarW    = 220;
            const double windowChrome = 40; // barre de titre + bordures

            double gameW = _nbColonnes * cellSize + gridPadding;
            double gameH = _nbLignes   * cellSize + gridPadding + arrowRow + headerRow;

            MinWidth  = gameW + sidebarW + windowChrome;
            MinHeight = gameH + windowChrome;

            if (Width  < MinWidth)  Width  = MinWidth;
            if (Height < MinHeight) Height = MinHeight;
        }

        private void InitialiserInfoJoueurs()
        {
            _brushJ1 = UiState.Player1Color;
            _brushJ2 = UiState.Player2Color;

            EllipseJ1.Fill         = _brushJ1;
            EllipseJ2.Fill         = _brushJ2;
            EllipseTourJoueur.Fill = _brushJ1; // Joueur 1 commence

            TxtNomJ1.Text = "Joueur 1";
            TxtNomJ2.Text = UiState.ModeJeu == "JvsIA"
                ? "IA - " + DifficulteVersNom(UiState.ConfigurationPartie?.DifficulteIA ?? 2)
                : "Joueur 2";

            var config = UiState.ConfigurationPartie;
            if (config is { ChronoActif: true })
            {
                _chronoRestant       = config.TempsLimiteParTour;
                _previousJoueurIndex = 0;
                TxtTemps.Text        = _chronoRestant + "s";

                _timerChrono = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _timerChrono.Tick += (s, e) =>
                {
                    if (_chronoRestant > 0) _chronoRestant--;
                    TxtTemps.Text = _chronoRestant + "s";
                };
                _timerChrono.Start();
            }
        }

        private static string DifficulteVersNom(int niveau) => niveau switch
        {
            1 => "Facile",
            3 => "Difficile",
            4 => "Expert",
            _ => "Normal"
        };

        // ── Rendu ────────────────────────────────────────────────────────────
        private void MettreAJourGrille()
        {
            var grille = _partie.LePlateau.Grille;
            for (int l = 0; l < _nbLignes; l++)
            {
                for (int c = 0; c < _nbColonnes; c++)
                {
                    _cellules[l, c].Fill = grille[l, c] switch
                    {
                        1 => _brushJ1,
                        2 => _brushJ2,
                        _ => BrushVide
                    };
                }
            }
        }

        private void MettreAJourTour()
        {
            int idx  = _partie.IndexJoueurCourant;
            string nom = idx == 0 ? TxtNomJ1.Text : TxtNomJ2.Text;
            TxtTourJoueur.Text     = $"Tour de {nom}";
            EllipseTourJoueur.Fill = idx == 0 ? _brushJ1 : _brushJ2;

            var accent = (Brush)FindResource("AccentColor");
            CardJoueur1.BorderBrush = idx == 0 ? accent : Brushes.Transparent;
            CardJoueur2.BorderBrush = idx == 1 ? accent : Brushes.Transparent;

            // Réinitialiser le décompte affiché à chaque nouveau tour (y compris si l'IA joue
            // avant le prochain cycle de polling de 150 ms, ce qui ferait rater le changement d'index).
            if (_timerChrono != null && _partie.NumTour != _previousNumTour)
            {
                _previousNumTour     = _partie.NumTour;
                _previousJoueurIndex = idx;
                _chronoRestant       = UiState.ConfigurationPartie?.TempsLimiteParTour ?? 0;
                TxtTemps.Text        = _chronoRestant + "s";
            }
        }

        // ── Fin de manche ────────────────────────────────────────────────────
        private void AfficherFinPartie(int indexGagnant)
        {
            _jeuEnCours = false;

            if (indexGagnant == -1)
            {
                TxtTitreFinPartie.Text     = "Match nul";
                TxtSousTitreFinPartie.Text = "";
            }
            else if (indexGagnant == 0)
            {
                TxtTitreFinPartie.Text     = "Victoire !";
                TxtSousTitreFinPartie.Text = "du Joueur 1";
            }
            else
            {
                bool vsIA = UiState.ModeJeu == "JvsIA";
                TxtTitreFinPartie.Text     = vsIA ? "Défaite"      : "Victoire !";
                TxtSousTitreFinPartie.Text = vsIA ? "L'IA a gagné" : "du Joueur 2";
            }

            TxtScoreJ1.Text = _partie.Joueurs[0].NbPoints.ToString();
            TxtScoreJ2.Text = _partie.Joueurs[1].NbPoints.ToString();
            MettreAJourGrille();
            OverlayFinPartie.Visibility = Visibility.Visible;
        }

        // ── Lancement du jeu ─────────────────────────────────────────────────
        private void DemarrerJeu()
        {
            _jeuEnCours = true;
            Task.Run(() => _partie.BoucleDeJeu());
        }

        // ── Handlers ─────────────────────────────────────────────────────────
        private void BtnFleche_Click(object sender, RoutedEventArgs e)
        {
            int col = (int)((Button)sender).Tag;
            _colonneSelectionnee = col;
            _colonneEnAttente    = col;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                    _colonneSelectionnee = Math.Max(0, _colonneSelectionnee - 1);
                    SurlignierBouton(_colonneSelectionnee);
                    break;
                case Key.Right:
                    _colonneSelectionnee = Math.Min(_nbColonnes - 1, _colonneSelectionnee + 1);
                    SurlignierBouton(_colonneSelectionnee);
                    break;
                case Key.Enter:
                case Key.Space:
                    _colonneEnAttente = _colonneSelectionnee;
                    break;
                case Key.Escape:
                    OverlaySauvegarder.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SurlignierBouton(int index)
        {
            var accent  = (Brush)FindResource("AccentColor");
            var surface = (Brush)FindResource("SurfaceColor");
            for (int i = 0; i < _boutonsFleches.Count; i++)
                _boutonsFleches[i].Background = i == index ? accent : surface;
        }

        private void BtnSauvegarder_Click(object sender, RoutedEventArgs e)
        {
            OverlaySauvegarder.Visibility = Visibility.Visible;
        }

        private void BtnAbandonner_Click(object sender, RoutedEventArgs e)
        {
            OverlayAbandonner.Visibility = Visibility.Visible;
        }

        private void BtnAccordRegles_Click(object sender, RoutedEventArgs e)
        {
            if (ChkNesPlusAfficherRegles.IsChecked == true)
                UiState.AfficherRegles = false;
            OverlayRegles.Visibility   = Visibility.Collapsed;
            OverlayTutoriel.Visibility = Visibility.Visible;
        }

        private void BtnComprisTutoriel_Click(object sender, RoutedEventArgs e)
        {
            if (ChkNePlusAfficherTutoriel.IsChecked == true)
                UiState.AfficherTutoriel = false;
            OverlayTutoriel.Visibility = Visibility.Collapsed;
            DemarrerJeu();
        }

        private void BtnComprisPause_Click(object sender, RoutedEventArgs e)
        {
            OverlayPause.Visibility = Visibility.Collapsed;
            _timerPause?.Start();
        }

        private void BtnRejouer_Click(object sender, RoutedEventArgs e)
        {
            OverlayFinPartie.Visibility = Visibility.Collapsed;
            _jeuEnCours      = true;
            _userVeutRejouer = true;
            _rejouerEvent.Set(); // débloque DemanderRejouer → retourne true → Rejouer() + boucle continue
        }

        private void BtnQuitterFinPartie_Click(object sender, RoutedEventArgs e)
        {
            _userVeutRejouer = false;
            _rejouerEvent.Set(); // débloque DemanderRejouer → retourne false → BoucleDeJeu s'arrête
            new MenuPrincipal().Show();
            Close();
        }

        private void BtnOuiSauvegarder_Click(object sender, RoutedEventArgs e)
        {
            new GestionnaireSauvegarde().Sauvegarder(_partie, "slot1");
            new MenuPrincipal().Show();
            Close();
        }

        private void BtnNonSauvegarder_Click(object sender, RoutedEventArgs e)
        {
            OverlaySauvegarder.Visibility = Visibility.Collapsed;
        }

        private void BtnOuiAbandonner_Click(object sender, RoutedEventArgs e)
        {
            _partie.Joueurs[_partie.IndexJoueurCourant].Abandonner();
            OverlayAbandonner.Visibility = Visibility.Collapsed;
        }

        private void BtnNonAbandonner_Click(object sender, RoutedEventArgs e)
        {
            OverlayAbandonner.Visibility = Visibility.Collapsed;
        }
    }
}
