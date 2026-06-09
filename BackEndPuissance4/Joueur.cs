namespace BackEndPuissance4
{
    /// <summary>
    /// Modèle commun à tout participant à la partie, humain ou IA.
    /// Ne peut pas être instanciée directement : utiliser <see cref="JoueurReel"/> ou <see cref="JoueurIA"/>.
    /// </summary>
    public abstract class Joueur
    {
        protected int id;
        protected bool aAbandonne;
        protected int nbPoints;
        protected int type; // 0 = joueur réel, 1 = IA

        protected Joueur(int id, int type)
        {
            this.id         = id;
            this.type       = type;
            this.aAbandonne = false;
            this.nbPoints   = 0;
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        public int Id       => id;
        public int NbPoints => nbPoints;

        // ── Méthode abstraite ─────────────────────────────────────────────────

        /// <summary>
        /// Demande au joueur de choisir et d'exécuter un coup sur le plateau.
        /// Implémentée différemment dans <see cref="JoueurReel"/> (saisie humaine)
        /// et dans <see cref="JoueurIA"/> (algorithme MinMax).
        /// </summary>
        /// <param name="plateau">Plateau de jeu courant passé par référence.</param>
        public abstract void JouerCoup(Plateau plateau);

        // ── Méthodes concrètes ────────────────────────────────────────────────

        /// <summary>
        /// Bascule <see cref="aAbandonne"/> à <c>true</c>, signalant un forfait
        /// au gestionnaire de partie qui doit immédiatement clore la manche.
        /// </summary>
        public void Abandonner()
        {
            aAbandonne = true;
        }

        /// <summary>
        /// Incrémente le score persistant du joueur d'une unité.
        /// Appelée par le gestionnaire de session à chaque victoire
        /// (par alignement ou par forfait adverse).
        /// </summary>
        public void AjouterPoint()
        {
            nbPoints++;
        }

        /// <summary>
        /// Remet <see cref="aAbandonne"/> à <c>false</c> sans toucher au score.
        /// Permet de relancer une nouvelle manche dans la même session.
        /// </summary>
        public void ResetEtat()
        {
            aAbandonne = false;
        }

        /// <summary>Restaure le score depuis une sauvegarde sans passer par <see cref="AjouterPoint"/>.</summary>
        /// <param name="points">Valeur sauvegardée de <see cref="nbPoints"/>.</param>
        public void RestaurerPoints(int points) => nbPoints = points;

        /// <summary>
        /// Indique si le joueur a abandonné la manche en cours.
        /// </summary>
        /// <returns><c>true</c> si le joueur a déclaré forfait.</returns>
        public bool GetAbandon()
        {
            return aAbandonne;
        }

        /// <summary>
        /// Retourne le type du joueur pour la reconstruction lors d'une sauvegarde.
        /// </summary>
        /// <returns>0 pour un joueur réel, 1 pour une IA.</returns>
        public new int GetType()
        {
            return type;
        }
    }
}
