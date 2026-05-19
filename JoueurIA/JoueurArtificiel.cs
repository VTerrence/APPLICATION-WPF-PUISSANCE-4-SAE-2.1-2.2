using BackEndPuissance4;
using System.Windows.Media.TextFormatting;

namespace JoueurIA
{
    /// <summary>
    /// Représente un joueur contrôlé par l'ordinateur utilisant l'algorithme Minimax avec élagage Alpha-Beta.
    /// </summary>
    public class JoueuArtificiel : Joueur
    {

        /// <summary>
        /// Initialise une nouvelle instance du joueur artificiel (IA).
        /// </summary>
        /// <param name="id">L'identifiant unique du joueur (ex: 1 ou 2).</param>
        /// <param name="config">La configuration de la partie contenant notamment la difficulté (profondeur IA).</param>
        public JoueuArtificiel(int id, Configuration config) : base(id, 1){}


        /// <summary>
        /// Calcule et joue le meilleur coup possible sur le plateau en fonction de la profondeur configurée.
        /// C'est le point d'entrée appelé par le moteur de jeu lors du tour de l'IA.
        /// </summary>
        /// <param name="plateau">Le plateau de jeu réel sur lequel le pion final sera placé.</param>
        public override void JouerCoup(Plateau plateau)
        {
            int profondeur = plateau.Config.GetProfondeurIA(); // chercher la profondeur dans la configuration du plateau
            int meilleurScore = int.MinValue + 1;  // On utilise int.MinValue+1 pour définir le score initial du meilleur coup
            int meilleurColonne = -1;

            int score;


            for (int col = 0; col < plateau.Config.NbColonnes; col++)
            {
                if (plateau.EstCoupValide(col))
                {
                    Plateau plateauSim = plateau.Copier();
                    plateauSim.PlacerPion(col, Id);

                    NoeudDecision enfant = new NoeudDecision(plateauSim, col, profondeur - 1);
                    score = MinMax(enfant, profondeur - 1, false, int.MinValue + 1, int.MaxValue - 1);

                    if (score > meilleurScore)
                    {
                        meilleurScore = score;
                        meilleurColonne = col;
                    }
                }
            }

            // Sécurité : on vérifie qu'une colonne a bien été trouvée
            if (meilleurColonne != -1)
            {
                plateau.PlacerPion(meilleurColonne, Id);
            }
            else
            {
                throw new Exception("Aucun coup valide trouvé pour le joueur IA");
            }
        }


        /// <summary>
        /// Explore de manière récursive l'arbre des coups possibles pour évaluer un état du plateau.
        /// Utilise l'élagage Alpha-Beta pour ignorer les branches inutiles et gagner en performance.
        /// </summary>
        /// <param name="noeud">Le noeud de décision contenant l'état simulé du plateau à évaluer.</param>
        /// <param name="profondeur">Le nombre de coups restants à anticiper avant de s'arrêter.</param>
        /// <param name="estMaximisant">Vrai si c'est le tour de l'IA (qui cherche le score maximum), Faux pour l'adversaire (minimum).</param>
        /// <param name="alpha">Le meilleur score (le plus haut) déjà garanti pour l'IA dans cette branche.</param>
        /// <param name="beta">Le meilleur score (le plus bas) déjà garanti pour l'adversaire dans cette branche.</param>
        /// <returns>Le score évalué de cet état du plateau.</returns>
        public int MinMax(NoeudDecision noeud, int profondeur, bool estMaximisant, int alpha, int beta)
        {
            //  ------------ Conditions d'arrêt -----------
            if (noeud.VerifierGagnant())
            {
                // Si le noeud est gagnant pour le joueur maximisant,
                // on retourne une évaluation très basse, sinon très haute
                // ps : on utilise int.MinValue+1 et int.MaxValue-1
                // pour éviter les problèmes d'overflow lors de l'ajout
                // ou de la soustraction de scores dans les appels récursifs
                return estMaximisant ? int.MinValue+1 : int.MaxValue-1; 
            }

            if (noeud.EstPlein())
            {
                return 0; // Évaluation neutre pour les feuilles
            }
            /*
            if (profondeur <= 0)
            {
                return Evaluateur.Evaluer(noeud.Etatplateau, id);
            }
            */


            //  ------------ Generation des enfants du noeud de décision -----------
            int idJoueur = estMaximisant ? id : 3-id; // Id du joueur actuel
            for(int i = 0; i < noeud.EtatDuPlateau.Config.NbColonnes; i++)
            {
                if (noeud.EtatDuPlateau.EstCoupValide(i))
                {
                    Plateau plateauSim = noeud.EtatDuPlateau.Copier();
                    plateauSim.PlacerPion(i, idJoueur);
                    NoeudDecision enfant = new NoeudDecision(plateauSim, i, profondeur - 1);
                    noeud.AjouterEnfant(enfant);
                }
            }


            //  ------------ Sélection de la meilleure branche -----------
            // branche maximisante : on cherche à maximiser le score

            if (estMaximisant)
            {
                int meilleurScore = int.MinValue + 1;
                foreach (NoeudDecision enfant in noeud.Enfants)
                {
                    int score = MinMax(enfant, profondeur - 1, false, alpha, beta);
                    meilleurScore = Math.Max(meilleurScore, score);

                    alpha = Math.Max(alpha, score);
                    if (alpha >= beta) {break;} // Coupure beta
                }
                return meilleurScore;
            }
            // branche minimisante : on cherche à minimiser le score
            else
            {
                int meilleurScore = int.MaxValue - 1;
                foreach (NoeudDecision enfant in noeud.Enfants)
                {
                    int score = MinMax(enfant, profondeur - 1, true, alpha, beta);
                    meilleurScore = Math.Min(meilleurScore, score);

                    beta = Math.Min(beta, score);
                    if (alpha >= beta) { break; } // Coupure alpha
                }
                return meilleurScore;
            }
        }
    }
}
