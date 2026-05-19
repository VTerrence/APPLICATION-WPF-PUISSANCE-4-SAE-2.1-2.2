using BackEndPuissance4;
using System.Windows.Media.TextFormatting;

namespace JoueurIA
{
    public class JoueuArtificiel : Joueur
    {

        public JoueuArtificiel(int id, Configuration config) : base(id, 1){}


        public override void JouerCoup(Plateau plateau)
        {
            int profondeur = plateau.Config.GetProfondeurIA();
            int meilleurScore = int.MinValue;
            int meilleurColonne = -1;

            int score;

            /*
            for(int col = 0; col < plateau.Config.NbColonnes; col++)
            {     
                if (plateau.EstCoupValide(col))
                {
                    Plateau plateauSim = plateau.Copier();
                    plateauSim.PlacerPion(col, Id);

                    NoeudDecision enfant = new NoeudDecision(plateauSim, col, profondeur - 1);
                    score = MinMax(enfant, profondeur - 1, false);

                    if(score > meilleurScore) 
                    {
                        meilleurScore = score;
                        meilleurColonne = col;
                    }
                }
            }

            plateau.PlacerPion(meilleurColonne, Id);

            */
        }

        /*
        public static int MinMax(NoeudDecision noeud, int profondeur, bool estMaximisant)
        {
            // Implémentation de l'algorithme MinMax
            // Retourne le score de la position actuelle
            return 0; // Placeholder
        }
        */

    }
}
