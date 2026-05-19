namespace BackEndPuissance4
{

    public enum TypeJoueur { Humain, IA }
    /// <summary>
    /// Centralise les paramètres d'une partie avant son lancement.
    /// Garantit la cohérence des règles et fournit les réglages de l'IA.
    /// </summary>
    public class Configuration
    {
        private int nbLignes;
        private int nbColonnes;
        private int nbAligner;
        private int tempsLimiteParTour;
        private bool chronoActif;
        private int difficulteIA; // valeur comprise entre 1 et 4
        public TypeJoueur TypeJoueur1 { get; set; } = TypeJoueur.Humain;
        public TypeJoueur TypeJoueur2 { get; set; } = TypeJoueur.IA;

        public Configuration(int nbLignes, int nbColonnes, int nbAligner,
                              int tempsLimiteParTour, bool chronoActif, int difficulteIA)
        {
            this.nbLignes           = nbLignes;
            this.nbColonnes         = nbColonnes;
            this.nbAligner          = nbAligner;
            this.tempsLimiteParTour = tempsLimiteParTour;
            this.chronoActif        = chronoActif;
            this.difficulteIA       = Math.Clamp(difficulteIA, 1, 4);
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        public int NbLignes           { get => nbLignes;           set => nbLignes           = value; }
        public int NbColonnes         { get => nbColonnes;         set => nbColonnes         = value; }
        public int NbAligner          { get => nbAligner;          set => nbAligner          = value; }
        public int TempsLimiteParTour { get => tempsLimiteParTour; set => tempsLimiteParTour = value; }
        public bool ChronoActif       { get => chronoActif;        set => chronoActif        = value; }
        public int DifficulteIA
        {
            get => difficulteIA;
            set => difficulteIA = Math.Clamp(value, 1, 4);
        }

        // ── Méthodes publiques ────────────────────────────────────────────────

        /// <summary>
        /// Vérifie la cohérence mathématique des paramètres de la partie.
        /// Par exemple, on ne peut pas demander d'aligner 7 pions sur une grille 5x5.
        /// </summary>
        /// <returns>
        /// <c>true</c> si tous les paramètres sont valides ; <c>false</c> sinon.
        /// </returns>
        public bool ValiderParametres()
        {
            if (nbLignes   < 1) return false;
            if (nbColonnes < 1) return false;
            if (nbAligner  < 2) return false;

            // nbAligner doit tenir dans au moins une direction de la grille
            if (nbAligner > nbLignes && nbAligner > nbColonnes) return false;

            if (tempsLimiteParTour < 1) return false;

            return true;
        }

        /// <summary>
        /// Calcule la profondeur de recherche de l'arbre MinMax
        /// en fonction du niveau de difficulté choisi.
        /// Niveau 1 → profondeur 2, niveau 4 → profondeur 8.
        /// </summary>
        /// <returns>Profondeur entière à passer à l'algorithme MinMax.</returns>
        public int GetProfondeurIA()
        {
            return difficulteIA * 2;
        }
    }
}
