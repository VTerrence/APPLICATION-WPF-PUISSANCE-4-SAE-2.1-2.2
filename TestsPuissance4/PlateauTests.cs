using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    public class PlateauTests
    {
        private static Configuration Config6x7() => new Configuration(6, 7, 4, 30, false, 1);

        // ── EstCoupValide ─────────────────────────────────────────────────────

        [Fact]
        public void EstCoupValide_ColonneValide_RetourneVrai()
        {
            var p = new Plateau(Config6x7());
            Assert.True(p.EstCoupValide(0));
            Assert.True(p.EstCoupValide(6));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(7)]
        [InlineData(100)]
        public void EstCoupValide_ColonneHorsLimite_RetourneFaux(int col)
        {
            var p = new Plateau(Config6x7());
            Assert.False(p.EstCoupValide(col));
        }

        [Fact]
        public void EstCoupValide_ColonnePleine_RetourneFaux()
        {
            var config = new Configuration(2, 7, 4, 30, false, 1); // 2 lignes seulement
            var p = new Plateau(config);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 2); // colonne 0 pleine
            Assert.False(p.EstCoupValide(0));
        }

        // ── PlacerPion ────────────────────────────────────────────────────────

        [Fact]
        public void PlacerPion_CoupValide_RetourneVrai()
        {
            var p = new Plateau(Config6x7());
            Assert.True(p.PlacerPion(3, 1));
        }

        [Fact]
        public void PlacerPion_ColonneNegative_RetourneFaux()
        {
            var p = new Plateau(Config6x7());
            Assert.False(p.PlacerPion(-1, 1));
        }

        [Fact]
        public void PlacerPion_ColonneHorsLimite_RetourneFaux()
        {
            var p = new Plateau(Config6x7());
            Assert.False(p.PlacerPion(7, 1));
        }

        [Fact]
        public void PlacerPion_GraviteSimulee_PionDansLaDerniereCase()
        {
            var p = new Plateau(Config6x7()); // 6 lignes, index 0 à 5
            p.PlacerPion(0, 1);
            Assert.Equal(1, p.Grille[5, 0]); // ligne 5 = fond de la grille
            Assert.Equal((5, 0), p.DernierCoup);
        }

        [Fact]
        public void PlacerPion_DeuxPionsMemeColonne_MonteDUneCase()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 2);
            Assert.Equal(1, p.Grille[5, 0]); // premier pion en bas
            Assert.Equal(2, p.Grille[4, 0]); // deuxième pion juste au-dessus
        }

        [Fact]
        public void PlacerPion_IncrementeNbPionsPoses()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(1, 2);
            Assert.Equal(2, p.NbPionsPoses);
        }

        [Fact]
        public void PlacerPion_MisAJourDernierCoup()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(3, 1);
            Assert.Equal((5, 3), p.DernierCoup);
            p.PlacerPion(3, 2);
            Assert.Equal((4, 3), p.DernierCoup);
        }

        // ── VerifierGagnant ───────────────────────────────────────────────────

        [Fact]
        public void VerifierGagnant_GrilleVide_RetourneFaux()
        {
            var p = new Plateau(Config6x7());
            Assert.False(p.VerifierGagnant());
        }

        [Fact]
        public void VerifierGagnant_AlignementHorizontal_RetourneVrai()
        {
            var p = new Plateau(Config6x7());
            // J1 aligne 4 pions en bas horizontalement : grille[5][0..3] = 1
            p.PlacerPion(0, 1);
            p.PlacerPion(1, 1);
            p.PlacerPion(2, 1);
            p.PlacerPion(3, 1);
            Assert.True(p.VerifierGagnant());
        }

        [Fact]
        public void VerifierGagnant_AlignementVertical_RetourneVrai()
        {
            var p = new Plateau(Config6x7());
            // J1 empile 4 pions dans la même colonne : grille[5..2][0] = 1
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            Assert.True(p.VerifierGagnant());
        }

        [Fact]
        public void VerifierGagnant_AlignementDiagonaleDescendante_RetourneVrai()
        {
            // Diagonale ↘ : J1 en (5,6), (4,5), (3,4), (2,3)
            // Remplissage nécessaire : col5×1, col4×2, col3×3 avec des pions J2
            var p = new Plateau(Config6x7());
            p.PlacerPion(5, 2); // grille[5][5] = 2
            p.PlacerPion(4, 2); // grille[5][4] = 2
            p.PlacerPion(4, 2); // grille[4][4] = 2
            p.PlacerPion(3, 2); // grille[5][3] = 2
            p.PlacerPion(3, 2); // grille[4][3] = 2
            p.PlacerPion(3, 2); // grille[3][3] = 2
            // Maintenant J1 s'installe en diagonale ↘
            p.PlacerPion(6, 1); // grille[5][6] = 1
            p.PlacerPion(5, 1); // grille[4][5] = 1
            p.PlacerPion(4, 1); // grille[3][4] = 1
            p.PlacerPion(3, 1); // grille[2][3] = 1 → DernierCoup = (2,3), axe (1,1) compte 4
            Assert.True(p.VerifierGagnant());
        }

        [Fact]
        public void VerifierGagnant_AlignementDiagonaleMontante_RetourneVrai()
        {
            // Diagonale ↗ : J1 en (5,0), (4,1), (3,2), (2,3)
            // Remplissage : col1×1, col2×2, col3×3 avec des pions J2
            var p = new Plateau(Config6x7());
            p.PlacerPion(1, 2); // grille[5][1] = 2
            p.PlacerPion(2, 2); // grille[5][2] = 2
            p.PlacerPion(2, 2); // grille[4][2] = 2
            p.PlacerPion(3, 2); // grille[5][3] = 2
            p.PlacerPion(3, 2); // grille[4][3] = 2
            p.PlacerPion(3, 2); // grille[3][3] = 2
            // J1 en diagonale ↗
            p.PlacerPion(0, 1); // grille[5][0] = 1
            p.PlacerPion(1, 1); // grille[4][1] = 1
            p.PlacerPion(2, 1); // grille[3][2] = 1
            p.PlacerPion(3, 1); // grille[2][3] = 1 → axe (1,-1) compte 4 en partant de (2,3)
            Assert.True(p.VerifierGagnant());
        }

        [Fact]
        public void VerifierGagnant_TroisAlignes_RetourneFaux()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(1, 1);
            p.PlacerPion(2, 1); // seulement 3 horizontalement
            Assert.False(p.VerifierGagnant());
        }

        // ── VerifierGrillePleine ──────────────────────────────────────────────

        [Fact]
        public void VerifierGrillePleine_GrilleVide_RetourneFaux()
        {
            var p = new Plateau(Config6x7());
            Assert.False(p.VerifierGrillePleine());
        }

        [Fact]
        public void VerifierGrillePleine_GrillePleine_RetourneVrai()
        {
            var config = new Configuration(2, 2, 4, 30, false, 1); // 2×2 = 4 cases
            var p = new Plateau(config);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 2);
            p.PlacerPion(1, 1);
            p.PlacerPion(1, 2);
            Assert.True(p.VerifierGrillePleine());
        }

        [Fact]
        public void VerifierGrillePleine_GrillePresquePleine_RetourneFaux()
        {
            var config = new Configuration(2, 2, 4, 30, false, 1);
            var p = new Plateau(config);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 2);
            p.PlacerPion(1, 1);
            // manque 1 case
            Assert.False(p.VerifierGrillePleine());
        }

        // ── Vider ─────────────────────────────────────────────────────────────

        [Fact]
        public void Vider_ReinitialiseLaGrilleEtLesCompteurs()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(1, 2);
            p.Vider();

            Assert.Equal(0, p.NbPionsPoses);
            Assert.Equal(0, p.Grille[5, 0]);
            Assert.Equal(0, p.Grille[5, 1]);
            Assert.Equal((-1, -1), p.DernierCoup);
        }

        [Fact]
        public void Vider_PermetDeRejouerSurLaMemeGrille()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.Vider();
            Assert.True(p.PlacerPion(0, 2)); // doit accepter le coup après vidage
        }

        // ── Copier ────────────────────────────────────────────────────────────

        [Fact]
        public void Copier_CopieProfonde_LOriginalEstInchange()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(3, 1);
            var copie = p.Copier();

            copie.PlacerPion(3, 2); // modifie la copie

            Assert.Equal(1, p.Grille[5, 3]);  // l'original est intact
            Assert.Equal(1, p.NbPionsPoses);  // compteur intact
        }

        [Fact]
        public void Copier_LaCopieContientLesMemesPions()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(2, 1);
            p.PlacerPion(4, 2);
            var copie = p.Copier();

            Assert.Equal(p.Grille[5, 2], copie.Grille[5, 2]);
            Assert.Equal(p.Grille[5, 4], copie.Grille[5, 4]);
            Assert.Equal(p.NbPionsPoses, copie.NbPionsPoses);
            Assert.Equal(p.DernierCoup,  copie.DernierCoup);
        }

        // ── RestaurerEtat ─────────────────────────────────────────────────────

        [Fact]
        public void RestaurerEtat_RestaureLaGrilleEtLeCompteur()
        {
            var p = new Plateau(Config6x7());
            int[,] grille = new int[6, 7];
            grille[5, 0] = 1;
            grille[5, 1] = 2;

            p.RestaurerEtat(grille, 2);

            Assert.Equal(1, p.Grille[5, 0]);
            Assert.Equal(2, p.Grille[5, 1]);
            Assert.Equal(2, p.NbPionsPoses);
            Assert.Equal((-1, -1), p.DernierCoup); // réinitialisé après restauration
        }


        // ── CompterDansColonne ────────────────────────────────────────────────

        [Fact]
        public void CompterDansColonne_ColonneVide_RetourneZero()
        {
            var p = new Plateau(Config6x7());
            Assert.Equal(0, p.CompterDansColonne(0, 1));
        }

        [Fact]
        public void CompterDansColonne_UnSeulPion_RetourneUn()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            Assert.Equal(1, p.CompterDansColonne(0, 1));
        }

        [Fact]
        public void CompterDansColonne_PlusieursPionsMemeJoueur_RetourneBonCompte()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            Assert.Equal(3, p.CompterDansColonne(0, 1));
        }

        [Fact]
        public void CompterDansColonne_PionsMixtes_CompteUniquementLeJoueurDemande()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1); // J1
            p.PlacerPion(0, 2); // J2
            p.PlacerPion(0, 1); // J1
            // Colonne 0 : J1=2, J2=1
            Assert.Equal(2, p.CompterDansColonne(0, 1));
            Assert.Equal(1, p.CompterDansColonne(0, 2));
        }

        [Fact]
        public void CompterDansColonne_PionsAutresColonnes_NInfluencePas()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(1, 1); // J1 dans colonne 1
            p.PlacerPion(2, 1); // J1 dans colonne 2
            Assert.Equal(0, p.CompterDansColonne(0, 1)); // colonne 0 toujours vide
        }

        [Fact]
        public void CompterDansColonne_ColonnePleine_RetourneNbLignes()
        {
            var config = new Configuration(3, 7, 4, 30, false, 1); // 3 lignes
            var p = new Plateau(config);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1); // colonne 0 pleine avec 3 pions J1
            Assert.Equal(3, p.CompterDansColonne(0, 1));
        }
    }
}
