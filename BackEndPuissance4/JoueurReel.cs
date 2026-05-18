namespace BackEndPuissance4
{
    /// <summary>Participant humain à la partie.</summary>
    public class JoueurReel : Joueur
    {
        /// <summary>
        /// Délégué assigné par l'UI pour fournir la colonne choisie par le joueur.
        /// </summary>
        public Func<int> DemanderColonne { get; set; }

        /// <summary>Initialise un joueur réel (type 0).</summary>
        /// <param name="id">Identifiant du joueur (1 ou 2).</param>
        public JoueurReel(int id) : base(id, 0)
        {
            DemanderColonne = () => -1;
        }

        /// <summary>
        /// Boucle jusqu'à ce qu'un coup valide soit posé ou que <see cref="Joueur.aAbandonne"/> soit <c>true</c>.
        /// </summary>
        /// <param name="plateau">Plateau de jeu courant.</param>
        public override void JouerCoup(Plateau plateau)
        {
            while (!aAbandonne)
            {
                int colonne = DemanderColonne();

                if (aAbandonne) break;

                if (plateau.EstCoupValide(colonne))
                {
                    plateau.PlacerPion(colonne, id);
                    break;
                }
            }
        }
    }
}
