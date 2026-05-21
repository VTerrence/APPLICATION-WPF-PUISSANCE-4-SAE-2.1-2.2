using BackEndPuissance4;
using System;

namespace JoueurIA
{
    internal class EvaluateurHeuristique
    {
        // Base de l'exponentielle pour pondérer chaque pion dans une fenêtre (ex: 1→1, 2→10, 3→100...)
        private const int BASE_SCORE = 10;

        /// <summary>
        /// Calcule le score heuristique global du plateau du point de vue de l'IA (idMax).
        /// </summary>
        /// <param name="plateau">Le plateau simulé à évaluer.</param>
        /// <param name="idMax">L'identifiant du joueur MAX (l'IA).</param>
        /// <returns>Un score entier : positif si avantageux pour l'IA, négatif si avantageux pour l'adversaire.</returns>
        public int Evaluer(Plateau plateau, int idMax)
        {
            // Détermination de l'ID de l'adversaire (idMin)
            int idMin = (idMax == 1) ? 2 : 1;

            int taille = plateau.Config.NbAligner;
            int lignes = plateau.Config.NbLignes;
            int colonnes = plateau.Config.NbColonnes;
            int score = 0;

            //Bonus du centre 
            int colonneCentre = colonnes / 2;
            int nbPionsCentre = plateau.CompterDansColonne(colonneCentre, idMax);
            score += nbPionsCentre * 3;

            // Cherche tout les alignements des pions
            // Axe Horizontal 
            for (int lign = 0; lign < lignes; lign++)
            {
                for (int col = 0; col <= colonnes - taille; col++)
                {
                    score += EvaluerFenetre(plateau.Grille, lign, col, 0, 1, taille, idMax, idMin);
                }
            }

            // Axe Vertical 
            for (int lign = 0; lign <= lignes - taille; lign++)
            {
                for (int col = 0; col < colonnes; col++)
                {
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 0, taille, idMax, idMin);
                }
            }

            // Diagonale descendante 
            for (int lign = 0; lign <= lignes - taille; lign++)
            {
                for (int col = 0; col <= colonnes - taille; col++)
                {
                    score += EvaluerFenetre(plateau.Grille, lign, col, 1, 1, taille, idMax, idMin);
                }
            }

            // Diagonale montante 
            for (int lign = taille - 1; lign < lignes; lign++)
            {
                for (int col = 0; col <= colonnes - taille; col++)
                {
                    score += EvaluerFenetre(plateau.Grille, lign, col, -1, 1, taille, idMax, idMin);
                }
            }

            return score;
        }


        /// <summary>
        /// Analyse une fenêtre et calcul un score.
        /// </summary>
        /// <param name="grille">La matrice représentant le plateau de jeu.</param>
        /// <param name="ligneDepart">L'indice de la ligne où commence la recherche.</param>
        /// <param name="colonneDepart">L'indice de la colonne où commence la recherche.</param>
        /// <param name="directionLigne">La direction vertical pour passer à la case suivante (ex: -1, 0, 1).</param>
        /// <param name="directionColonne">La direction horizontal dans laquel aller pour passer à la case suivante (ex: -1, 0, 1).</param>
        /// <param name="tailleFenetre">Le nombre pion pour gagner.</param>
        /// <param name="idIA">L'identifiant du joueur IA (joueur MAX).</param>
        /// <param name="idAdversaire">L'identifiant du joueur adverse (joueur MIN).</param>
        /// <returns>Le score de la fenêtre analysée.</returns>
        private int EvaluerFenetre(
            int[,] grille,
            int ligneDepart, int colonneDepart,
            int directionLigne, int directionColonne,
            int tailleFenetre, int idIA, int idAdversaire)
        {
            int pionsIA = 0;
            int pionsAdversaire = 0;

            // On inspecte les cases alignées à l'intérieur de cette fenêtre
            for (int etape = 0; etape < tailleFenetre; etape++)
            {
                int ligneActuelle = ligneDepart + (etape * directionLigne);
                int colonneActuelle = colonneDepart + (etape * directionColonne);

                int contenuCase = grille[ligneActuelle, colonneActuelle];

                if (contenuCase == idIA)
                    pionsIA++;
                else if (contenuCase == idAdversaire)
                    pionsAdversaire++;
            }

            // pion bloquer
            if (pionsIA > 0 && pionsAdversaire > 0)
                return 0;

            // ligne avantageuse pour l'ia
            if (pionsIA > 0)
                if 
                return ScorePions(pionsIA);

            // alignement défavorable pour l'ia
            if (pionsAdversaire > 0)
                return -ScorePions(pionsAdversaire);


            return 0;
        }

        /// <summary>
        /// Calcule la valeur exponentielle d'un groupe de pions alignés sans interférence.
        /// Formule : BASE_SCORE ^ (nbPions - 1)
        /// Exemples : 1 pion -> 1 | 2 pions -> 10 | 3 pions -> 100 | 4 pions -> 1000
        /// </summary>
        private int ScorePions(int nbPions)
        {
            int s = 1;
            for (int i = 1; i < nbPions; i++)
            {
                s *= BASE_SCORE;
            }
            return s;
        }
    }
}