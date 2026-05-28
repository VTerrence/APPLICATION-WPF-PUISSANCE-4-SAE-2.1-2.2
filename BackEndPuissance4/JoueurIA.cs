using BackEndPuissance4;
using System.Windows.Media.TextFormatting;

namespace BackEndPuissance4
{
    /// <summary>
    /// Représente un joueur contrôlé par l'ordinateur utilisant l'algorithme Minimax avec élagage Alpha-Beta.
    /// </summary>
    public class JoueurIA : Joueur
    {

        /// <summary>
        /// Initialise une nouvelle instance du joueur artificiel (IA).
        /// </summary>
        /// <param name="id">L'identifiant unique du joueur (ex: 1 ou 2).</param>
        public JoueurIA(int id) : base(id, 2) { }


        /// <summary>
        /// Calcule et joue le meilleur coup possible sur le plateau en fonction de la profondeur configurée.
        /// C'est le point d'entrée appelé par le moteur de jeu lors du tour de l'IA.
        /// </summary>
        /// <param name="plateau">Le plateau de jeu réel sur lequel le pion final sera placé.</param>
        public override void JouerCoup(Plateau plateau)
        {
            int profondeur = plateau.Config.GetProfondeurIA(); // chercher la profondeur dans la configuration du plateau

            // On utilise int.MinValue+1 et non int.MinValue, car sa négation provoquerait un overflow.
            int meilleurScore = int.MinValue + 1;
            int meilleurColonne = -1; // -1 signifie qu'aucune colonne n'a encore été sélectionnée

            int score;


            // On parcourt toutes les colonnes pour trouver celle qui maximise le score de l'IA.
            // Pour chaque coup valide, on simule le plateau et on lance MinMax en mode minimisant,
            // car après le coup de l'IA c'est au tour de l'adversaire de jouer.
            for (int col = 0; col < plateau.Config.NbColonnes; col++)
            {
                if (plateau.EstCoupValide(col))
                {
                    Plateau plateauSim = plateau.Copier(); // copie du plateau pour simuler
                                                           // le coup sans affecter le plateau réel
                    plateauSim.PlacerPion(col, Id);

                    // Création d'un noeud de décision pour cet état simulé du plateau
                    NoeudDecision enfant = new NoeudDecision(plateauSim, col, profondeur - 1);

                    // On passe false car après le coup de l'IA, c'est l'adversaire (minimisant) qui joue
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

            // Un noeud gagnant signifie que le joueur du tour precedent a gagne.
            // Si on est en phase maximisante, c'est que l'adversaire vient de gagner : score tres bas.
            // Si on est en phase minimisante, c'est que l'IA vient de gagner : score tres haut.
            if (noeud.VerifierGagnant())
            {
                // Si le noeud est gagnant pour le joueur maximisant,
                // on retourne une évaluation très basse, sinon très haute
                // ps : on utilise int.MinValue+1 et int.MaxValue-1
                // pour éviter les problèmes d'overflow lors de l'ajout
                // ou de la soustraction de scores dans les appels récursifs
                return estMaximisant ? int.MinValue + 1 : int.MaxValue - 1;
            }

            // Plateau rempli sans gagnant : match nul, score neutre
            if (noeud.EstPlein())
            {
                return 0; // Évaluation neutre pour les feuilles
            }

            // Profondeur atteinte : on évalue le plateau avec l'heuristique
            // plutôt que de continuer à explorer l'arbre
            if (profondeur <= 0)
            {
                return EvaluateurHeuristique.Evaluer(noeud.EtatDuPlateau, id);
            }


            //  ------------ Generation des enfants du noeud de décision -----------

            // L'IA (id) joue les tours maximisants, l'adversaire (3 - id) joue les tours minimisants.
            // Le calcul 3 - id fonctionne car les identifiants des joueurs sont toujours 1 et 2.
            int idJoueur = estMaximisant ? id : 3 - id; // Id du joueur actuel
            for (int i = 0; i < noeud.EtatDuPlateau.Config.NbColonnes; i++)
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

                    // On met à jour alpha  qui représente le meilleur score que l'IA peut garantir jusqu'ici
                    alpha = Math.Max(alpha, score);

                    // Coupure beta car l'adversaire dispose déjà d'une option moins bonne pour l'IA ailleurs.
                    // Il ne choisira jamais cette branche, inutile de continuer à l'explorer.
                    if (alpha >= beta) { break; } // Coupure beta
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

                    // On met à jour beta : il représente le meilleur score (le plus bas) que l'adversaire peut garantir
                    beta = Math.Min(beta, score);

                    // Coupure alpha : l'IA dispose déjà d'une option meilleure ailleurs.
                    // Elle ne choisira jamais cette branche, inutile de continuer à l'explorer.
                    if (alpha >= beta) { break; } // Coupure alpha
                }
                return meilleurScore;
            }
        }
    }
}