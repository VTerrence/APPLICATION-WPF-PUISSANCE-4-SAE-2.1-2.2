using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    public class PartieTests
    {
        private static Configuration Config() => new Configuration(6, 7, 4, 30, false, 1);

        // ── LancerSession ─────────────────────────────────────────────────────

        [Fact]
        public void LancerSession_InitialiseLesDeuxJoueurs()
        {
            var partie = new Partie(Config());
            partie.LancerSession();

            Assert.NotNull(partie.Joueurs[0]);
            Assert.NotNull(partie.Joueurs[1]);
            Assert.Equal(1, partie.Joueurs[0].Id);
            Assert.Equal(2, partie.Joueurs[1].Id);
        }

        [Fact]
        public void LancerSession_InitialiseLePlateau()
        {
            var partie = new Partie(Config());
            partie.LancerSession();

            Assert.NotNull(partie.LePlateau);
            Assert.Equal(0, partie.LePlateau.NbPionsPoses);
        }

        [Fact]
        public void LancerSession_IndexJoueurCourantEstZero()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            Assert.Equal(0, partie.IndexJoueurCourant);
        }

        // ── FinirManche ───────────────────────────────────────────────────────

        [Fact]
        public void FinirManche_J1Gagne_AjouteUnPointAJ1()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.NotifierFinManche = _ => { };

            partie.FinirManche(0);

            Assert.Equal(1, partie.Joueurs[0].NbPoints);
            Assert.Equal(0, partie.Joueurs[1].NbPoints);
        }

        [Fact]
        public void FinirManche_J2Gagne_AjouteUnPointAJ2()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.NotifierFinManche = _ => { };

            partie.FinirManche(1);

            Assert.Equal(0, partie.Joueurs[0].NbPoints);
            Assert.Equal(1, partie.Joueurs[1].NbPoints);
        }

        [Fact]
        public void FinirManche_MatchNul_AucunPoint()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.NotifierFinManche = _ => { };

            partie.FinirManche(-1);

            Assert.Equal(0, partie.Joueurs[0].NbPoints);
            Assert.Equal(0, partie.Joueurs[1].NbPoints);
        }

        [Fact]
        public void FinirManche_NotifieUIAvecBonIndex()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            int indexRecu = -99;
            partie.NotifierFinManche = idx => indexRecu = idx;

            partie.FinirManche(1);

            Assert.Equal(1, indexRecu);
        }

        [Fact]
        public void FinirManche_MatchNul_NotifieUIAvecMinusUn()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            int indexRecu = -99;
            partie.NotifierFinManche = idx => indexRecu = idx;

            partie.FinirManche(-1);

            Assert.Equal(-1, indexRecu);
        }

        // ── Rejouer ───────────────────────────────────────────────────────────

        [Fact]
        public void Rejouer_VideLePlateau()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.LePlateau.PlacerPion(0, 1);
            partie.LePlateau.PlacerPion(1, 2);

            partie.Rejouer();

            Assert.Equal(0, partie.LePlateau.NbPionsPoses);
        }

        [Fact]
        public void Rejouer_ResetIndexJoueurA0()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.RestaurerIndexJoueur(1);

            partie.Rejouer();

            Assert.Equal(0, partie.IndexJoueurCourant);
        }

        [Fact]
        public void Rejouer_ConserveLeScoreDesJoueurs()
        {
            var partie = new Partie(Config());
            partie.LancerSession();
            partie.NotifierFinManche = _ => { };
            partie.FinirManche(0); // J1 gagne → 1 point

            partie.Rejouer();

            Assert.Equal(1, partie.Joueurs[0].NbPoints);
        }

        // ── QuitterPartie ─────────────────────────────────────────────────────

        [Fact]
        public void QuitterPartie_SetteVeutQuitterAVrai()
        {
            var partie = new Partie(Config());
            partie.DemanderSauvegarde = () => false;

            partie.QuitterPartie();

            Assert.True(partie.VeutQuitter);
        }

        [Fact]
        public void QuitterPartie_SauvegardeConfirmee_SetteDoitSauvegarder()
        {
            var partie = new Partie(Config());
            partie.DemanderSauvegarde  = () => true;
            partie.SauvegarderPartie   = () => { };

            partie.QuitterPartie();

            Assert.True(partie.DoitSauvegarder);
        }

        [Fact]
        public void QuitterPartie_SauvegardeConfirmee_AppelleSauvegarderPartie()
        {
            var partie = new Partie(Config());
            bool sauvegardeDeclenchee = false;
            partie.DemanderSauvegarde  = () => true;
            partie.SauvegarderPartie   = () => sauvegardeDeclenchee = true;

            partie.QuitterPartie();

            Assert.True(sauvegardeDeclenchee);
        }

        [Fact]
        public void QuitterPartie_SauvegardeRefusee_NAppellePasSauvegarder()
        {
            var partie = new Partie(Config());
            bool sauvegardeDeclenchee = false;
            partie.DemanderSauvegarde  = () => false;
            partie.SauvegarderPartie   = () => sauvegardeDeclenchee = true;

            partie.QuitterPartie();

            Assert.False(sauvegardeDeclenchee);
            Assert.False(partie.DoitSauvegarder);
        }

        // ── RestaurerIndexJoueur ──────────────────────────────────────────────

        [Fact]
        public void RestaurerIndexJoueur_SetteIndexAUn()
        {
            var partie = new Partie(Config());
            partie.RestaurerIndexJoueur(1);
            Assert.Equal(1, partie.IndexJoueurCourant);
        }

        [Fact]
        public void RestaurerIndexJoueur_IndexTropGrand_EstClampeA1()
        {
            var partie = new Partie(Config());
            partie.RestaurerIndexJoueur(5);
            Assert.Equal(1, partie.IndexJoueurCourant);
        }

        [Fact]
        public void RestaurerIndexJoueur_IndexNegatif_EstClampeA0()
        {
            var partie = new Partie(Config());
            partie.RestaurerIndexJoueur(-1);
            Assert.Equal(0, partie.IndexJoueurCourant);
        }

    }
}

