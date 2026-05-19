namespace BackEndPuissance4
{
    /// <summary>Participant IA à la partie, basé sur l'algorithme MinMax.</summary>
    public class JoueurIA : Joueur
    {
        private readonly Configuration _config;

        /// <summary>Initialise un joueur IA (type 1).</summary>
        /// <param name="id">Identifiant du joueur (1 ou 2).</param>
        /// <param name="config">Configuration contenant la difficulté IA.</param>
        public JoueurIA(int id, Configuration config) : base(id, 1)
        {
            _config = config;
        }

        /// <summary>
        /// Choisit et pose un coup via MinMax.
        /// L'algorithme MinMax sera implémenté ici ; en attendant, joue dans la première colonne valide.
        /// </summary>
        /// <param name="plateau">Plateau de jeu courant.</param>
        public override void JouerCoup(Plateau plateau)
        {
            if (aAbandonne) return;

            int profondeur = _config.GetProfondeurIA();
            // TODO : appeler MinMax(plateau, profondeur) pour choisir la meilleure colonne.
            for (int c = 0; c < _config.NbColonnes; c++)
            {
                if (plateau.EstCoupValide(c))
                {
                    plateau.PlacerPion(c, id);
                    return;
                }
            }
        }
    }
}
