using JoueurIA;

namespace BackEndPuissance4
{
    /// <summary>
    /// Chef d'orchestre de la partie : coordonne le plateau, les joueurs et le chrono.
    /// Gère la succession des manches et la persistance des scores sur toute la session.
    /// </summary>
    public class Partie
    {
        private Plateau _lePlateau;
        private Joueur[] _joueurs;
        private Configuration _config;
        private int _indexJoueurCourant;
        private Chrono? _chrono;
        private volatile bool _veutQuitter;
        private bool _doitSauvegarder;

        // Distingue l'expiration du chrono de l'abandon volontaire du joueur.
        private volatile bool _tempsEcoule;

        /// <summary>Compteur de tours, incrémenté au début de chaque tour. Permet à l'UI de détecter un nouveau tour même si l'IA joue avant le prochain cycle de polling.</summary>
        public int NumTour { get; private set; } = 0;

        // ── Délégués pour l'interface utilisateur ─────────────────────────────

        /// <summary>Fourni par l'UI : demande si la partie doit être sauvegardée avant de quitter.</summary>
        public Func<bool> DemanderSauvegarde { get; set; } = () => false;

        /// <summary>Fourni par l'UI : demande si les joueurs veulent rejouer une nouvelle manche.</summary>
        public Func<bool> DemanderRejouer { get; set; } = () => false;

        /// <summary>
        /// Fourni par l'UI : notifie la fin d'une manche.
        /// Paramètre : index du gagnant (0 ou 1), ou -1 en cas de match nul.
        /// </summary>
        public Action<int> NotifierFinManche { get; set; } = _ => { };

        /// <summary>Fourni par le gestionnaire de sauvegarde : déclenche la sérialisation de la partie.</summary>
        public Action? SauvegarderPartie { get; set; }

        // ── Propriétés en lecture ─────────────────────────────────────────────

        /// <summary>Tableau des deux joueurs de la session.</summary>
        public Joueur[] Joueurs => _joueurs;

        /// <summary>Plateau de jeu courant.</summary>
        public Plateau LePlateau => _lePlateau;

        /// <summary>Indique si l'utilisateur a demandé à quitter.</summary>
        public bool VeutQuitter => _veutQuitter;

        /// <summary>Indique si une sauvegarde a été demandée lors du dernier appel à <see cref="QuitterPartie"/>.</summary>
        public bool DoitSauvegarder => _doitSauvegarder;

        /// <summary>Index du joueur dont c'est le tour (0 ou 1).</summary>
        public int IndexJoueurCourant => _indexJoueurCourant;

        /// <summary>
        /// Restaure l'index du joueur courant depuis une sauvegarde.
        /// Appelée uniquement par <see cref="GestionnaireSauvegarde"/>.
        /// </summary>
        public void RestaurerIndexJoueur(int index) => _indexJoueurCourant = Math.Clamp(index, 0, 1);

        // ── Constructeur ──────────────────────────────────────────────────────

        /// <summary>Initialise la partie avec les paramètres de jeu.</summary>
        /// <param name="config">Configuration contenant dimensions, chrono et difficulté IA.</param>
        public Partie(Configuration config)
        {
            _config             = config;
            _joueurs            = new Joueur[2];
            _lePlateau          = new Plateau(config);
            _indexJoueurCourant = 0;
            _veutQuitter        = false;
            _doitSauvegarder    = false;
            _tempsEcoule        = false;
        }

        // ── Méthodes publiques ────────────────────────────────────────────────

        /// <summary>
        /// Instancie le plateau et les joueurs selon la configuration.
        /// À appeler une seule fois avant <see cref="BoucleDeJeu"/>.
        /// L'index 1 sera remplacé par <c>JoueurIA</c> lorsque cette classe sera disponible.
        /// </summary>
        public void LancerSession()
        {
            _lePlateau  = new Plateau(_config);
            _joueurs[0] = _config.TypeJoueur1 == TypeJoueur.IA
                ? (Joueur) new JoueurIA.JoueurIA(1)
                : new JoueurReel(1);
            _joueurs[1] = _config.TypeJoueur2 == TypeJoueur.IA
                ? (Joueur) new JoueurIA.JoueurIA(2)
                : new JoueurReel(2);

            if (_config.ChronoActif)
                _chrono = new Chrono(_config.TempsLimiteParTour);
        }

        /// <summary>
        /// Boucle principale du jeu : enchaîne les tours jusqu'à ce que <see cref="_veutQuitter"/> soit vrai.
        /// Pour chaque tour : lance le chrono, attend le coup, vérifie la fin de manche et alterne les joueurs.
        /// </summary>
        public void BoucleDeJeu()
        {
            while (!_veutQuitter)
            {
                NumTour++;
                Joueur joueurCourant = _joueurs[_indexJoueurCourant];
                _tempsEcoule = false;

                // 1. Lance le chrono et surveille son expiration sur un thread séparé.
                CancellationTokenSource cts = new();
                if (_chrono != null)
                {
                    _chrono.Reset();
                    _chrono.Lancer();

                    Task.Run(() =>
                    {
                        while (!_chrono.EstEcoule() && !cts.IsCancellationRequested)
                            Thread.Sleep(100);

                        if (_chrono.EstEcoule())
                        {
                            _tempsEcoule = true;      // avant Abandonner() pour garantir l'ordre
                            joueurCourant.Abandonner();
                        }
                    }, cts.Token);
                }

                // 2. Attend le coup du joueur (bloquant).
                int nbPionsAvantCoup = _lePlateau.NbPionsPoses;
                try { joueurCourant.JouerCoup(_lePlateau); } catch { PlacerPionAleatoire(joueurCourant.Id); }

                // 3. Stoppe le chrono et la surveillance.
                _chrono?.Stopper();
                cts.Cancel();
                cts.Dispose();

                // 4. Pion aléatoire si le temps s'est écoulé ET que JouerCoup n'en a pas déjà posé un.
                //    (JoueurIA ne vérifie pas aAbandonne et place son pion avant de rendre la main,
                //    ce qui provoquerait une double-pose si on appelait PlacerPionAleatoire sans vérifier.)
                if (_tempsEcoule)
                {
                    if (_lePlateau.NbPionsPoses == nbPionsAvantCoup)
                        PlacerPionAleatoire(joueurCourant.Id);
                    joueurCourant.ResetEtat();
                }

                // 5. Vérifie victoire par alignement.
                if (_lePlateau.VerifierGagnant())
                {
                    FinirManche(_indexJoueurCourant);
                    if (!DemanderRejouer()) { _veutQuitter = true; break; }
                    Rejouer();
                    continue;
                }

                // 6. Vérifie match nul (grille pleine).
                if (_lePlateau.VerifierGrillePleine())
                {
                    FinirManche(-1);
                    if (!DemanderRejouer()) { _veutQuitter = true; break; }
                    Rejouer();
                    continue;
                }

                // 7. Vérifie abandon volontaire (hors expiration chrono).
                if (!_tempsEcoule && joueurCourant.GetAbandon())
                {
                    FinirManche(1 - _indexJoueurCourant);
                    if (!DemanderRejouer()) { _veutQuitter = true; break; }
                    Rejouer();
                    continue;
                }

                // 8. Alterne le joueur courant.
                _indexJoueurCourant = 1 - _indexJoueurCourant;
            }
        }

        /// <summary>
        /// Clôture une manche : ajoute un point au gagnant et notifie l'interface.
        /// </summary>
        /// <param name="indexGagnant">Index du joueur gagnant (0 ou 1), ou -1 pour match nul.</param>
        public void FinirManche(int indexGagnant)
        {
            _chrono?.Stopper();

            if (indexGagnant >= 0)
                _joueurs[indexGagnant].AjouterPoint();

            NotifierFinManche(indexGagnant);
        }

        /// <summary>
        /// Remet la manche à zéro sans toucher aux scores : vide le plateau
        /// et réinitialise l'état d'abandon des deux joueurs.
        /// </summary>
        public void Rejouer()
        {
            _lePlateau.Vider();
            foreach (Joueur j in _joueurs)
                j.ResetEtat();
            _indexJoueurCourant = 0;
        }

        /// <summary>
        /// Arrête proprement la session. Si l'utilisateur confirme la sauvegarde via
        /// <see cref="DemanderSauvegarde"/>, déclenche <see cref="SauvegarderPartie"/>.
        /// </summary>
        public void QuitterPartie()
        {
            _veutQuitter = true;
            _chrono?.Stopper();

            if (DemanderSauvegarde())
            {
                _doitSauvegarder = true;
                SauvegarderPartie?.Invoke();
            }
        }

        // ── Méthode privée ────────────────────────────────────────────────────

        // Place le pion de idJoueur dans une colonne valide tirée au sort.
        private void PlacerPionAleatoire(int idJoueur)
        {
            List<int> colonnesValides = new();
            for (int c = 0; c < _config.NbColonnes; c++)
                if (_lePlateau.EstCoupValide(c))
                    colonnesValides.Add(c);

            if (colonnesValides.Count > 0)
                _lePlateau.PlacerPion(
                    colonnesValides[Random.Shared.Next(colonnesValides.Count)],
                    idJoueur);
        }
    }
}
