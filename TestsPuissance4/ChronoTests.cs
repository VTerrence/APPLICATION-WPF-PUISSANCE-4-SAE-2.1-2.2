using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    public class ChronoTests
    {
        [Fact]
        public void Constructeur_InitialiseDureeRestante()
        {
            var chrono = new Chrono(30);
            Assert.Equal(30, chrono.DureeRestante);
        }

        [Fact]
        public void EstEcoule_DureePositive_RetourneFaux()
        {
            var chrono = new Chrono(30);
            Assert.False(chrono.EstEcoule());
        }

        [Fact]
        public void EstEcoule_DureeInitialeZero_RetourneVrai()
        {
            // Chrono créé avec 0 secondes : immédiatement écoulé
            var chrono = new Chrono(0);
            Assert.True(chrono.EstEcoule());
        }

        [Fact]
        public void Reset_RestaureLaDureeInitiale()
        {
            var chrono = new Chrono(30);
            // On simule un décompte manuel pour tester Reset sans attendre le vrai timer
            chrono.Lancer();
            chrono.Stopper();
            chrono.Reset();
            Assert.Equal(30, chrono.DureeRestante);
        }

        [Fact]
        public void Stopper_ApresDemarrage_GeleLeDureeRestante()
        {
            var chrono = new Chrono(10);
            chrono.Lancer();
            chrono.Stopper();
            int valeurAuStop = chrono.DureeRestante;

            // Attendre 1,5 secondes : si le timer est bien arrêté, rien ne change
            Thread.Sleep(1500);

            Assert.Equal(valeurAuStop, chrono.DureeRestante);
        }

        [Fact]
        public void Lancer_DemarreLeDecompte()
        {
            var chrono = new Chrono(10);
            chrono.Lancer();

            // Attendre un peu plus d'une seconde pour que le timer décrémente
            Thread.Sleep(1200);
            chrono.Stopper();

            Assert.True(chrono.DureeRestante <= 9, $"Attendu ≤ 9, obtenu {chrono.DureeRestante}");
        }

        [Fact]
        public void Lancer_PuisReset_RestaureLaDuree()
        {
            var chrono = new Chrono(5);
            chrono.Lancer();
            Thread.Sleep(1200); // laisse décémenter d'1 seconde
            chrono.Stopper();
            chrono.Reset();
            Assert.Equal(5, chrono.DureeRestante);
        }
    }
}
