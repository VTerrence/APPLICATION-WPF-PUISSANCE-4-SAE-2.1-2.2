namespace BackEndPuissance4
{
    /// <summary>
    /// Représentation physique et logique de l'espace de jeu.
    /// Gère l'état de la grille, la gravité, et la validation de fin de manche.
    /// </summary>
    public class Plateau
    {
        private int[,] grille;
        private Configuration config;
        private int nbPionsPoses;
        private (int ligne, int colonne) dernierCoup;

        public int[,] Grille                             => grille;
        public int NbPionsPoses                          => nbPionsPoses;
        public (int ligne, int colonne) DernierCoup      => dernierCoup;
        public Configuration Config                      => config;

        public Plateau(Configuration config)
        {
            this.config   = config;
            grille        = new int[config.NbLignes, config.NbColonnes];
            nbPionsPoses  = 0;
            dernierCoup   = (-1, -1);
        }

        // ── Méthodes publiques ────────────────────────────────────────────────

        /// <summary>
        /// Vérifie si une colonne peut recevoir un pion :
        /// l'indice doit être dans les limites et la case du haut doit être libre.
        /// </summary>
        /// <param name="colonne">Indice de la colonne (base 0).</param>
        /// <returns><c>true</c> si le placement est possible.</returns>
        public bool EstCoupValide(int colonne)
        {
            if (colonne < 0 || colonne >= config.NbColonnes) return false;
            return grille[0, colonne] == 0;
        }

        /// <summary>
        /// Place le pion du joueur <paramref name="id"/> dans la colonne indiquée
        /// en simulant la gravité (parcours de bas en haut).
        /// Met à jour <see cref="DernierCoup"/> et <see cref="NbPionsPoses"/>.
        /// </summary>
        /// <param name="colonne">Indice de la colonne cible.</param>
        /// <param name="id">Identifiant du joueur (1 ou 2).</param>
        /// <returns><c>true</c> si le pion a été posé, <c>false</c> si la colonne est pleine ou invalide.</returns>
        public bool PlacerPion(int colonne, int id)
        {
            if (!EstCoupValide(colonne)) return false;

            for (int ligne = config.NbLignes - 1; ligne >= 0; ligne--)
            {
                if (grille[ligne, colonne] == 0)
                {
                    grille[ligne, colonne] = id;
                    nbPionsPoses++;
                    dernierCoup = (ligne, colonne);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Vérifie si le dernier coup posé a créé un alignement gagnant.
        /// N'analyse que les quatre directions passant par <see cref="DernierCoup"/>,
        /// évitant ainsi un parcours exhaustif O(n²) de la grille.
        /// </summary>
        /// <returns><c>true</c> si une victoire est détectée.</returns>
        public bool VerifierGagnant()
        {
            if (dernierCoup.ligne == -1) return false;

            int id = grille[dernierCoup.ligne, dernierCoup.colonne];

            // (deltaLigne, deltaColonne) pour chaque axe : H, V, diag↘, diag↗
            (int dL, int dC)[] axes = { (0, 1), (1, 0), (1, 1), (1, -1) };

            foreach (var (dL, dC) in axes)
            {
                if (CompterAlignement(dernierCoup.ligne, dernierCoup.colonne, dL, dC, id) >= config.NbAligner)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Indique si la grille est entièrement remplie (match nul possible).
        /// Complexité O(1) grâce au compteur <see cref="NbPionsPoses"/>.
        /// </summary>
        /// <returns><c>true</c> si toutes les cases sont occupées.</returns>
        public bool VerifierGrillePleine()
        {
            return nbPionsPoses == config.NbLignes * config.NbColonnes;
        }

        /// <summary>
        /// Réinitialise complètement la grille pour démarrer une nouvelle partie.
        /// </summary>
        public void Vider()
        {
            Array.Clear(grille, 0, grille.Length);
            nbPionsPoses = 0;
            dernierCoup  = (-1, -1);
        }

        /// <summary>
        /// Restaure l'état interne depuis une sauvegarde.
        /// <see cref="DernierCoup"/> est remis à (-1,-1) : il sera mis à jour au prochain <see cref="PlacerPion"/>.
        /// </summary>
        /// <param name="grilleSource">Grille sauvegardée (mêmes dimensions que la grille courante).</param>
        /// <param name="nbPions">Nombre de pions posés sauvegardé.</param>
        public void RestaurerEtat(int[,] grilleSource, int nbPions)
        {
            Array.Copy(grilleSource, grille, grille.Length);
            nbPionsPoses = nbPions;
            dernierCoup  = (-1, -1);
        }

        /// <summary>
        /// Crée une copie profonde de ce plateau (grille recopiée case par case).
        /// Indispensable pour que l'algorithme MinMax simule des coups futurs
        /// sans altérer le plateau réel de la partie.
        /// </summary>
        /// <returns>Nouvelle instance de <see cref="Plateau"/> identique à l'original.</returns>
        public Plateau Copier()
        {
            Plateau copie = new Plateau(config);

            for (int l = 0; l < config.NbLignes; l++)
                for (int c = 0; c < config.NbColonnes; c++)
                    copie.grille[l, c] = grille[l, c];

            copie.nbPionsPoses = nbPionsPoses;
            copie.dernierCoup  = dernierCoup;
            return copie;
        }


        /// <summary>
        /// Compte le nombre de pions appartenant à un joueur donné dans une colonne.
        /// </summary>
        /// <param name="col">Index de la colonne à analyser.</param>
        /// <param name="id">Identifiant du joueur (valeur stockée dans la grille).</param>
        /// <returns>Le nombre de pions du joueur dans la colonne.</returns>
        public int CompterDansColonne(int col, int id)
        {
            int total = 0;

            // Parcourt toutes les lignes de la colonne donnée
            for (int l = 0; l < config.NbLignes; l++)
            {
                // Vérifie si la case appartient au joueur
                if (grille[l, col] == id)
                    total++;
            }

            return total;
        }

        // ── Méthode privée ────────────────────────────────────────────────────

        // Compte les pions consécutifs de `id` sur l'axe (dLigne, dCol),
        // en partant de (ligne, col) et en explorant les deux sens.
        private int CompterAlignement(int ligne, int col, int dLigne, int dCol, int id)
        {
            int total = 1; // le pion de dernierCoup lui-même

            // Sens positif
            int l = ligne + dLigne, c = col + dCol;
            while (l >= 0 && l < config.NbLignes && c >= 0 && c < config.NbColonnes && grille[l, c] == id)
            {
                total++;
                l += dLigne;
                c += dCol;
            }

            // Sens négatif
            l = ligne - dLigne;
            c = col - dCol;
            while (l >= 0 && l < config.NbLignes && c >= 0 && c < config.NbColonnes && grille[l, c] == id)
            {
                total++;
                l -= dLigne;
                c -= dCol;
            }

            return total;
        }
    }
}
