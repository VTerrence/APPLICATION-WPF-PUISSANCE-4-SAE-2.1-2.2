using Microsoft.VisualStudio.TestTools.UnitTesting;
using BackEndPuissance4;
using JoueurIA;

namespace TestJoueurIA
{
    // Joueur réel = id 1 | IA = id 2
    [TestClass]
    public class JoueurArtificielTests
    {
        private static Configuration Config(int difficulte = 10)
        {
           return new Configuration(6, 7, 4, 30, false, difficulte);
        }
           


        // ── JouerCoup ─────────────────────────────────────────────────────────

        [TestMethod]
        public void JouerCoup_PlaceExactementUnPion()
        {
            var plateau = new Plateau(Config());
            new JoueuArtificiel(id: 2).JouerCoup(plateau);
            Assert.AreEqual(1, plateau.NbPionsPoses);
        }


        [TestMethod]
        public void JouerCoup_ColonneChoisieEstDansLesLimites()
        {
            var config = Config();
            var plateau = new Plateau(config);
            new JoueuArtificiel(2).JouerCoup(plateau);

            (int _, int col) = plateau.DernierCoup;

            Assert.IsTrue(col >= 0 && col < config.NbColonnes,
                $"Colonne jouée ({col}) hors des limites [0, {config.NbColonnes - 1}]");
        }

        [TestMethod]
        public void JouerCoup_NePasJouerDansUneColonnePleine()
        {
            var config = new Configuration(2, 7, 4, 30, false, 1);
            var plateau = new Plateau(config);

            plateau.PlacerPion(3, 1);
            plateau.PlacerPion(3, 2); // col 3 pleine

            new JoueuArtificiel(id: 2).JouerCoup(plateau);
            (int _, int col) = plateau.DernierCoup;

            Assert.AreNotEqual(3, col,
                "L'IA a joué dans une colonne pleine — EstCoupValide n'est pas vérifié");
        }

        [TestMethod]
        public void JouerCoup_SeuleColonneDisponible_JoueSansException()
        {
            var config = new Configuration(2, 7, 4, 30, false, 1);
            var plateau = new Plateau(config);

            for (int col = 0; col < 6; col++)
            {
                plateau.PlacerPion(col, 1);
                plateau.PlacerPion(col, 2);
            }
            new JoueuArtificiel(2).JouerCoup(plateau); // col 6 = seule colonne libre
            Assert.AreEqual(2, plateau.Grille[1, 6]);
        }


        // ── Saisir sa propre victoire ─────────────────────────────────────────

        [TestMethod]
        public void JouerCoup_VictoireImmediateHorizontale_IAGagne()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(0, 2);
            plateau.PlacerPion(1, 2);
            plateau.PlacerPion(2, 2); // 3 pions IA en col 0,1,2 → col 3 libre

            new JoueuArtificiel(2).JouerCoup(plateau);

            Assert.IsTrue(plateau.VerifierGagnant(),
                "L'IA n'a pas saisi sa victoire horizontale évidente");
        }

        [TestMethod]
        public void JouerCoup_VictoireImmediateVerticale_IAGagne()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(0, 2);
            plateau.PlacerPion(0, 2);
            plateau.PlacerPion(0, 2); // 3 pions IA empilés col 0

            new JoueuArtificiel(2).JouerCoup(plateau);
            Assert.IsTrue(plateau.VerifierGagnant(),
                "L'IA n'a pas saisi sa victoire verticale évidente");
        }


        // ── Bloquer le joueur réel ────────────────────────────────────────────

        [TestMethod]
        public void JouerCoup_BloquerVictoireImminentHorizontale()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(0, 1);
            plateau.PlacerPion(1, 1);
            plateau.PlacerPion(2, 1); // 3 pions joueur réel en col 0,1,2 → col 3 doit être bloquée

            new JoueuArtificiel(2).JouerCoup(plateau);
            Assert.AreEqual(2, plateau.Grille[5, 3],
                "L'IA n'a pas bloqué la victoire imminente du joueur réel en col 3");
        }

        [TestMethod]
        public void JouerCoup_BloquerVictoireImminenteVerticale()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(0, 1);
            plateau.PlacerPion(0, 1);
            plateau.PlacerPion(0, 1); // 3 pions joueur réel empilés col 0
            new JoueuArtificiel(id: 2).JouerCoup(plateau);
            Assert.AreEqual(2, plateau.Grille[2, 0],
                "L'IA n'a pas bloqué la victoire imminente verticale du joueur réel en col 0");
        }


        // ── Priorité : gagner plutôt que bloquer ──────────────────────────────

        [TestMethod]
        public void JouerCoup_PeutGagnerEtBloquer_PrefereGagner()
        {
            var plateau = new Plateau(Config(difficulte: 2));

            // IA peut gagner col 3
            plateau.PlacerPion(0, 2);
            plateau.PlacerPion(1, 2);
            plateau.PlacerPion(2, 2);

            // joueur réel aussi
            plateau.PlacerPion(4, 1);
            plateau.PlacerPion(5, 1);
            plateau.PlacerPion(6, 1); 

            new JoueuArtificiel(2).JouerCoup(plateau);
            Assert.IsTrue(plateau.VerifierGagnant(),
                "L'IA a préféré bloquer plutôt que gagner");
        }


        // ── MinMax ────────────────────────────────────────────────────────────

        [TestMethod]
        public void MinMax_NoeudOuIAVientDeGagner_RetourneValeurPositive()
        {
            var plateau = new Plateau(Config());
            plateau.PlacerPion(0, 2);
            plateau.PlacerPion(1, 2);
            plateau.PlacerPion(2, 2);
            plateau.PlacerPion(3, 2); // victoire IA

            var noeud = new NoeudDecision(plateau, col: 3, profondeur: 0);
            var ia = new JoueuArtificiel(id: 2);

            int score = ia.MinMax(noeud, 0, estMaximisant: false, int.MinValue + 1, int.MaxValue - 1);
            Assert.AreEqual(int.MaxValue - 1, score);
        }

        [TestMethod]
        public void MinMax_NoeudOuJoueurReelVientDeGagner_RetourneValeurNegative()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(0, 1);
            plateau.PlacerPion(1, 1);
            plateau.PlacerPion(2, 1);
            plateau.PlacerPion(3, 1); // victoire joueur réel

            var noeud = new NoeudDecision(plateau, 3, profondeur: 0);
            var ia = new JoueuArtificiel(2);

            int score = ia.MinMax(noeud, 0, estMaximisant: true, int.MinValue + 1, int.MaxValue - 1);

            Assert.AreEqual(int.MinValue + 1, score);
        }

        [TestMethod]
        public void MinMax_ProfondeurZero_RetourneExactementLeScoreHeuristique()
        {
            var plateau = new Plateau(Config());

            plateau.PlacerPion(3, 2); // pion IA au centre

            var noeud = new NoeudDecision(plateau, col: 3, profondeur: 0);
            var ia = new JoueuArtificiel(2);
            int scoreMinMax = ia.MinMax(noeud, 0, true, int.MinValue + 1, int.MaxValue - 1);
            int scoreAttendu = EvaluateurHeuristique.Evaluer(plateau, 2);
            Assert.AreEqual(scoreAttendu, scoreMinMax);
        }

        [TestMethod]
        public void MinMax_PlateauPleinSansVainqueur_RetourneZero()
        {
            var config = new Configuration(1, 4, 4, 30, false, 1);
            var plateau = new Plateau(config);

            // plateau plein
            plateau.PlacerPion(0, 1);
            plateau.PlacerPion(1, 2);
            plateau.PlacerPion(2, 1);
            plateau.PlacerPion(3, 2); 

            var noeud = new NoeudDecision(plateau, col: 3, profondeur: 2);
            var ia = new JoueuArtificiel(2);
            int score = ia.MinMax(noeud, 2, estMaximisant: true, int.MinValue + 1, int.MaxValue - 1);

            Assert.AreEqual(0, score); // match nul
        }

        [TestMethod]
        //vérifier si il prends la victoire
        public void MinMax_VictoireIAMeilleurQueScoreHeuristique()
        {
            var plateauGagnant = new Plateau(Config());

            plateauGagnant.PlacerPion(0, 2);
            plateauGagnant.PlacerPion(1, 2);
            plateauGagnant.PlacerPion(2, 2);
            plateauGagnant.PlacerPion(3, 2); 

            var plateauOrdinaire = new Plateau(Config());
            plateauOrdinaire.PlacerPion(3, 2); // un seul pion au centre

            var ia = new JoueuArtificiel(id: 2);
            int scoreGagnant = ia.MinMax(new NoeudDecision(plateauGagnant, 3, 0), 0, false, int.MinValue + 1, int.MaxValue - 1);
            int scoreOrdinaire = ia.MinMax(new NoeudDecision(plateauOrdinaire, 3, 0), 0, false, int.MinValue + 1, int.MaxValue - 1);

            Assert.IsGreaterThan(scoreOrdinaire, scoreGagnant, "Un noeud gagnant doit avoir un score supérieur à un noeud ordinaire");
        }
    }
}