using BackEndPuissance4;

namespace BackEndPuissance4
{
    public class EvaluateurHeuristique
    {

        // Score de base utilisé pour le calcul exponentiel des fenêtres.
        // Chaque pion supplémentaire multiplie le score par BASE_SCORE.
        const int BASE_SCORE = 10;

        /// <summary>
        /// Calcule le score heuristique global du plateau du point de vue de l'IA (idMax).
        /// </summary>
        /// <param name="plateau">Le plateau simulé à évaluer.</param>
        /// <param name="idMax">L'identifiant de l'ia.</param>
        /// <returns>Un score entier : positif si avantageux pour l'IA, négatif si avantageux pour l'adversaire.</returns>
        public static int Evaluer(Plateau plateau, int idMax)
        {

            // L'adversaire est toujours l'autre joueur et les IDs sont possible sont 1 et 2
            // donc 3 - idMax donne l'adversaire.
            int idMin = 3 - idMax;

            // Nombre de pions à aligner pour gagner (ex: 4 au Puissance 4)
            int taille = plateau.Config.NbAligner;

            int lignes = plateau.Config.NbLignes;
            int colonnes = plateau.Config.NbColonnes;
            int score = 0;

            // Bonus du centre car jouer au centre offre plus de possibilités d'alignement,
            // on donne donc un bonus de points à chaque pion de l'IA présent dans la colonne centrale.
            int colonneCentre = colonnes / 2; 
            int nbPionsCentre = plateau.CompterDansColonne(colonneCentre, idMax);
            score += nbPionsCentre * 3;

            // Evaluer les fenêtres sur l'Axe horizontal
            // On glisse une fenêtre de largeur `taille` sur chaque ligne
            for (int lign = 0; lign < lignes; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 0, 1, taille, idMax, idMin);

            // Evaluer les fenêtres sur l'Axe vertical
            // On glisse une fenêtre de hauteur `taille` sur chaque colonne
            for (int lign = 0; lign <= lignes - taille; lign++)
                for (int col = 0; col < colonnes; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 0, taille, idMax, idMin);

            // Evaluer les fenêtres sur la Diagonale descendante 
            // Direction : bas-droite dirLigne=+1, dirCol=+1
            for (int lign = 0; lign <= lignes - taille; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 1, taille, idMax, idMin);

            // Evaluer les fenêtres sur la Diagonale montante
            // Direction : haut-droite dirLigne=-1, dirCol=+1, donc on part des lignes basses
            for (int lign = taille - 1; lign < lignes; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, -1, 1, taille, idMax, idMin);

            return score;
        }


        /// <summary>
        /// Analyse une fenêtre et calcule un score.
        /// </summary>
        private static int EvaluerFenetre(
            int[,] grille,
            int ligneDepart, int colonneDepart,
            int directionLigne, int directionColonne,
            int tailleFenetre, int idIA, int idAdversaire)
        {
            int pionsIA = 0;
            int pionsAdversaire = 0;

            // Parcours des cases de la fenêtre selon la direction donnée
            for (int etape = 0; etape < tailleFenetre; etape++)
            {
                // obtenir le contenu de la case à la position actuelle de la fenêtre
                int contenuCase = grille[
                    ligneDepart + etape * directionLigne,
                    colonneDepart + etape * directionColonne];

                if (contenuCase == idIA) pionsIA++;
                else if (contenuCase == idAdversaire) pionsAdversaire++;
                // Les cases vides (0) ne sont comptabilisées ni d'un côté ni de l'autre
            }

            // Si les deux joueurs ont des pions dans la fenêtre, elle est bloquée :
            // aucun alignement complet n'est possible, on ne score pas.
            if (pionsIA > 0 && pionsAdversaire > 0)
                return 0; // fenêtre bloquée

            // Fenêtre favorable à l'IA : score positif
            if (pionsIA > 0)
                return ScorePions(pionsIA, tailleFenetre);

            // Fenêtre favorable à l'adversaire : score négatif (menace à contrer)
            if (pionsAdversaire > 0)
                return -ScorePions(pionsAdversaire, tailleFenetre);

            return 0;
        }


        /// <summary>
        /// Score exponentiel : BASE_SCORE ^ (nbPions - 1)
        /// Exemples : 1→1, 2→10, 3→100, 4→1000
        /// </summary>
        private static int ScorePions(int nbPions, int taille)
        {
            // Victoire complète : score maximal fixe pour éviter l'overflow
            // On soustrait un offset pour permettre des comparaisons sans débordement
            if (nbPions >= taille)
                return int.MaxValue - 100000;

            // Calcul itératif de BASE_SCORE^(nbPions-1)
            // Ex : 1 pion s=1 ; 2 pions  s=10 ; 3 pions s=100
            int s = 1;
            for (int i = 1; i < nbPions; i++)
                s *= BASE_SCORE;

            return s;
        }
    }
}