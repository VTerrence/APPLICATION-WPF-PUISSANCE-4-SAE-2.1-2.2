using BackEndPuissance4;
using System.Collections.Generic;

namespace BackEndPuissance4
{
    /// <summary>
    /// Représente un noeud dans l'arbre de décision de l'algorithme Minimax.
    /// Chaque nœud stocke un état simulé du plateau et les coups enfants possibles.
    /// </summary>
    public class NoeudDecision
    {
        public Plateau EtatDuPlateau { get; }
        public int Colonne { get; }
        public List<NoeudDecision> Enfants { get; }


        /// <summary>
        /// Initialise un nouveau noeud de décision en simulant un coup précis.
        /// </summary>
        /// <param name="plateauSim">Le plateau courant à copier et simuler.</param>
        /// <param name="col">L'indice de la colonne jouée pour atteindre cet état.</param>
        /// <param name="profondeur">La profondeur actuelle dans l'arbre de recherche.</param>
        public NoeudDecision(Plateau plateauSim, int col, int profondeur)
        {
            EtatDuPlateau = plateauSim.Copier();
            Colonne = col;
            Enfants = new List<NoeudDecision>();
        }


        /// <summary>
        /// Ajoute un noeud enfant représentant un coup futur possible à ce noeud.
        /// </summary>
        /// <param name="enfant">Le noeud de décision enfant à l'état inférieur.</param>
        public void AjouterEnfant(NoeudDecision enfant)
        {
            Enfants.Add(enfant);
        }


        /// <summary>
        /// Vérifie si la grille du plateau associée à ce noeud est totalement remplie.
        /// Utile pour détecter un match nul.
        /// </summary>
        /// <returns>true si plus aucun coup n'est jouable ; sinon false.</returns>
        public bool EstPlein()
        {
            return EtatDuPlateau.VerifierGrillePleine();
        }


        /// <summary>
        /// Vérifie si l'état actuel de ce plateau simulé possède un vainqueur.
        /// (Recherche d'un alignement de x pions ou x: le Nb de pions Nécéssaire Pour Gagner ).
        /// </summary>
        /// <returns>true si un joueur a gagné sur ce plateau sinon false.</returns>
        public bool VerifierGagnant()
        {
            return EtatDuPlateau.VerifierGagnant();
        }
    }
}