using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    /// <summary>
    /// Teste les méthodes concrètes de la classe abstraite Joueur via JoueurReel,
    /// et teste les comportements spécifiques de JoueurReel (délégué DemanderColonne).
    /// </summary>
    public class JoueurTests
    {
        private static Configuration Config() => new Configuration(6, 7, 4, 30, false, 1);

        // ── Joueur (méthodes concrètes testées via JoueurReel) ────────────────

        [Fact]
        public void Id_EstCorrectementInitialise()
        {
            var j = new JoueurReel(2);
            Assert.Equal(2, j.Id);
        }

        [Fact]
        public void NbPoints_InitialementZero()
        {
            var j = new JoueurReel(1);
            Assert.Equal(0, j.NbPoints);
        }

        [Fact]
        public void AjouterPoint_IncrementeLeScore()
        {
            var j = new JoueurReel(1);
            j.AjouterPoint();
            j.AjouterPoint();
            Assert.Equal(2, j.NbPoints);
        }

        [Fact]
        public void RestaurerPoints_SetteLeScoreDirectement()
        {
            var j = new JoueurReel(1);
            j.RestaurerPoints(7);
            Assert.Equal(7, j.NbPoints);
        }

        [Fact]
        public void GetAbandon_SansAbandon_RetourneFaux()
        {
            var j = new JoueurReel(1);
            Assert.False(j.GetAbandon());
        }

        [Fact]
        public void Abandonner_SetteAbandonAVrai()
        {
            var j = new JoueurReel(1);
            j.Abandonner();
            Assert.True(j.GetAbandon());
        }

        [Fact]
        public void ResetEtat_ApreAbandon_AbandonRevientAFaux()
        {
            var j = new JoueurReel(1);
            j.Abandonner();
            j.ResetEtat();
            Assert.False(j.GetAbandon());
        }

        [Fact]
        public void ResetEtat_NeTouchePasAuScore()
        {
            var j = new JoueurReel(1);
            j.AjouterPoint();
            j.AjouterPoint();
            j.ResetEtat();
            Assert.Equal(2, j.NbPoints);
        }

        [Fact]
        public void GetType_JoueurReel_RetourneZero()
        {
            var j = new JoueurReel(1);
            Assert.Equal(0, j.GetType());
        }

        // ── JoueurReel : JouerCoup ────────────────────────────────────────────

        [Fact]
        public void JouerCoup_ColonneValideRetournee_PlaceLePionSurLePlateau()
        {
            var plateau = new Plateau(Config());
            var joueur  = new JoueurReel(1);
            joueur.DemanderColonne = () => 3;

            joueur.JouerCoup(plateau);

            Assert.Equal(1, plateau.Grille[5, 3]);
            Assert.Equal(1, plateau.NbPionsPoses);
        }

        [Fact]
        public void JouerCoup_DejaAbandonne_SortSansPoserDePion()
        {
            var plateau = new Plateau(Config());
            var joueur  = new JoueurReel(1);
            joueur.Abandonner(); // abandon avant même d'entrer dans la boucle
            joueur.DemanderColonne = () => 0;

            joueur.JouerCoup(plateau);

            Assert.Equal(0, plateau.NbPionsPoses);
        }

        [Fact]
        public void JouerCoup_ColonneInvalidePuisValide_AttendUnCoupValide()
        {
            var plateau = new Plateau(Config());
            var joueur  = new JoueurReel(1);
            int appels  = 0;

            // 1er appel : colonne -1 (invalide) ; 2e appel : colonne 2 (valide)
            joueur.DemanderColonne = () =>
            {
                appels++;
                return appels == 1 ? -1 : 2;
            };

            joueur.JouerCoup(plateau);

            Assert.Equal(2, appels);
            Assert.Equal(1, plateau.Grille[5, 2]);
        }

        [Fact]
        public void JouerCoup_DemanderColonneDefautRetourneMoinsUn_SortAvecAbandon()
        {
            // Si DemanderColonne retourne -1 en permanence et qu'on déclenche un abandon
            // depuis un autre thread, la boucle doit se terminer.
            var plateau = new Plateau(Config());
            var joueur  = new JoueurReel(1);
            joueur.DemanderColonne = () =>
            {
                joueur.Abandonner(); // abandon au premier appel
                return -1;           // coup invalide → la boucle vérifiera aAbandonne
            };

            joueur.JouerCoup(plateau);

            Assert.Equal(0, plateau.NbPionsPoses);
            Assert.True(joueur.GetAbandon());
        }
    }
}
