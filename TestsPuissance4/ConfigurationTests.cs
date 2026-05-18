using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    public class ConfigurationTests
    {
        [Fact]
        public void ValiderParametres_ConfigStandard_RetourneVrai()
        {
            var config = new Configuration(6, 7, 4, 30, false, 2);
            Assert.True(config.ValiderParametres());
        }

        [Theory]
        [InlineData(0, 7, 4, 30)]  // NbLignes = 0
        [InlineData(6, 0, 4, 30)]  // NbColonnes = 0
        [InlineData(6, 7, 1, 30)]  // NbAligner < 2
        [InlineData(6, 7, 4, 0)]   // TempsLimite = 0
        public void ValiderParametres_ParametresInvalides_RetourneFaux(int l, int c, int a, int t)
        {
            var config = new Configuration(l, c, a, t, false, 1);
            Assert.False(config.ValiderParametres());
        }

        [Fact]
        public void ValiderParametres_NbAlignerSupAuxDeuxDimensions_RetourneFaux()
        {
            // 8 > 6 (lignes) ET 8 > 7 (colonnes) → impossible d'aligner
            var config = new Configuration(6, 7, 8, 30, false, 1);
            Assert.False(config.ValiderParametres());
        }

        [Fact]
        public void ValiderParametres_NbAlignerEgalNbColonnes_RetourneVrai()
        {
            // nbAligner = 7 = NbColonnes → possible horizontalement
            var config = new Configuration(6, 7, 7, 30, false, 1);
            Assert.True(config.ValiderParametres());
        }

        [Fact]
        public void ValiderParametres_NbAlignerEgalNbLignes_RetourneVrai()
        {
            // nbAligner = 6 = NbLignes → possible verticalement
            var config = new Configuration(6, 7, 6, 30, false, 1);
            Assert.True(config.ValiderParametres());
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 4)]
        [InlineData(3, 6)]
        [InlineData(4, 8)]
        public void GetProfondeurIA_RetourneDeuxFoisLaDifficulte(int difficulte, int profondeurAttendue)
        {
            var config = new Configuration(6, 7, 4, 30, false, difficulte);
            Assert.Equal(profondeurAttendue, config.GetProfondeurIA());
        }

        [Theory]
        [InlineData(0, 1)]   // clampé à 1 (minimum)
        [InlineData(5, 4)]   // clampé à 4 (maximum)
        [InlineData(-1, 1)]  // clampé à 1
        public void DifficulteIA_ValeurHorsBornes_EstClampee(int saisie, int attendu)
        {
            var config = new Configuration(6, 7, 4, 30, false, saisie);
            Assert.Equal(attendu, config.DifficulteIA);
        }

        [Fact]
        public void DifficulteIA_SetterHorsBornes_EstClampe()
        {
            var config = new Configuration(6, 7, 4, 30, false, 2);
            config.DifficulteIA = 10;
            Assert.Equal(4, config.DifficulteIA);
            config.DifficulteIA = -5;
            Assert.Equal(1, config.DifficulteIA);
        }

        [Fact]
        public void Proprietes_ModifiablesApresCreation()
        {
            var config = new Configuration(6, 7, 4, 30, false, 2);
            config.NbLignes           = 5;
            config.NbColonnes         = 5;
            config.NbAligner          = 3;
            config.TempsLimiteParTour = 60;
            config.ChronoActif        = true;

            Assert.Equal(5,    config.NbLignes);
            Assert.Equal(5,    config.NbColonnes);
            Assert.Equal(3,    config.NbAligner);
            Assert.Equal(60,   config.TempsLimiteParTour);
            Assert.True(config.ChronoActif);
        }
    }
}
