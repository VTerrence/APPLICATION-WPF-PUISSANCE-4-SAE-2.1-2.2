using BackEndPuissance4;

namespace JoueurIA
{
    internal class EvaluateurHeuristique
    {
        private const int BASE_SCORE = 10;

        /// <summary>
        /// Calcule le score heuristique global du plateau du point de vue de l'IA (idMax).
        /// </summary>
        /// <param name="plateau">Le plateau simulé à évaluer.</param>
        /// <param name="idMax">L'identifiant du joueur MAX (l'IA).</param>
        /// <returns>Un score entier : positif si avantageux pour l'IA, négatif si avantageux pour l'adversaire.</returns>
        public int Evaluer(Plateau plateau, int idMax)
        {
            int idMin = (idMax == 1) ? 2 : 1;
            int taille = plateau.Config.NbAligner;
            int lignes = plateau.Config.NbLignes;
            int colonnes = plateau.Config.NbColonnes;
            int score = 0;

            // Bonus du centre
            int colonneCentre = colonnes / 2;
            int nbPionsCentre = plateau.CompterDansColonne(colonneCentre, idMax);
            score += nbPionsCentre * 3;

            // Axe horizontal
            for (int lign = 0; lign < lignes; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 0, 1, taille, idMax, idMin);

            // Axe vertical
            for (int lign = 0; lign <= lignes - taille; lign++)
                for (int col = 0; col < colonnes; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 0, taille, idMax, idMin);

            // Diagonale descendante 
            for (int lign = 0; lign <= lignes - taille; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 1, taille, idMax, idMin);

            // Diagonale montante
            for (int lign = taille - 1; lign < lignes; lign++)
                for (int col = 0; col <= colonnes - taille; col++)
                    score += EvaluerFenetre(plateau.Grille, lign, col, -1, 1, taille, idMax, idMin);

            return score;
        }


        /// <summary>
        /// Analyse une fenêtre et calcule un score.
        /// </summary>
        private int EvaluerFenetre(
            int[,] grille,
            int ligneDepart, int colonneDepart,
            int directionLigne, int directionColonne,
            int tailleFenetre, int idIA, int idAdversaire)
        {
            int pionsIA = 0;
            int pionsAdversaire = 0;

            for (int etape = 0; etape < tailleFenetre; etape++)
            {
                int contenuCase = grille[
                    ligneDepart + etape * directionLigne,
                    colonneDepart + etape * directionColonne];

                if (contenuCase == idIA) pionsIA++;
                else if (contenuCase == idAdversaire) pionsAdversaire++;
            }

            if (pionsIA > 0 && pionsAdversaire > 0) 
                return 0; // fenêtre bloquée

            if (pionsIA > 0) 
                return ScorePions(pionsIA, tailleFenetre);

            if (pionsAdversaire > 0) 
                return -ScorePions(pionsAdversaire, tailleFenetre);

            return 0;
        }


        /// <summary>
        /// Score exponentiel : BASE_SCORE ^ (nbPions - 1)
        /// Exemples : 1→1, 2→10, 3→100, 4→1000
        /// </summary>
        private int ScorePions(int nbPions, int taille)
        {
            // Victoire complète : score maximal fixe pour éviter l'overflow
            if (nbPions >= taille)
                return int.MaxValue - 100000;

            int s = 1;
            for (int i = 1; i < nbPions; i++)
                s *= BASE_SCORE;

            return s;
        }
    }
}