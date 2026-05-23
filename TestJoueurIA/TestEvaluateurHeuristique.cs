using Microsoft.VisualStudio.TestTools.UnitTesting;
using BackEndPuissance4;
using JoueurIA;

namespace TestJoueurIA
{
    [TestClass]
    public class EvaluateurHeuristiqueTests
    {
        // Joueur réel = id 1, IA = id 2
        private static Configuration Config6x7() => new Configuration(6, 7, 4, 30, false, 1);


        //  Cas de base 
        [TestMethod]
        public void Evaluer_PlateauVide_RetourneZero()
        {
            var p = new Plateau(Config6x7());
            Assert.AreEqual(0, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_UnPionIA_ColonneCentre_RetourneScorePositif()
        {
            // Bonus centre : +3 | Horizontal : +4 | Vertical : +3 | Total : 10
            var p = new Plateau(Config6x7());
            p.PlacerPion(3, 2); // IA place un pion en colonne centre
            Assert.AreEqual(10, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_UnPionJoueurReel_ColonneCentre_ScoreNegatifPourIA()
        {
            // Même position mais pion du joueur réel — pas de bonus centre pour l'IA → -7
            var p = new Plateau(Config6x7());
            p.PlacerPion(3, 1); // joueur réel place un pion en colonne centre
            Assert.AreEqual(-7, EvaluateurHeuristique.Evaluer(p, 2));
        }

        [TestMethod]
        public void Evaluer_PlateauVide_MemeScorePourIAEtJoueurReel()
        {
            // Plateau vide → aucun avantage pour personne
            var p = new Plateau(Config6x7());
            Assert.AreEqual(0, EvaluateurHeuristique.Evaluer(p, 2)); // vu par l'IA
            Assert.AreEqual(0, EvaluateurHeuristique.Evaluer(p, 1)); // vu par le joueur réel
        }


        // Score positif / négatif

        [TestMethod]
        public void Evaluer_PionIA_ScoreStrictementPositifPourIA()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(3, 2); // l'IA joue
            Assert.IsGreaterThan(0, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_PionJoueurReel_ScoreStrictementNegatifPourIA()
        {
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1); // le joueur réel joue
            Assert.IsLessThan(0, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }


        // ── Scores exacts vérifiés fenêtre par fenêtre ────────────────────────

        [TestMethod]
        public void Evaluer_DeuxPionsIA_Horizontaux_ScoreExact()
        {
            // L'IA place deux pions adjacents en colonnes 2 et 3 → score simulé : 39
            var p = new Plateau(Config6x7());
            p.PlacerPion(2, 2);
            p.PlacerPion(3, 2);
            Assert.AreEqual(39, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_TroisPionsIA_Verticaux_ScoreExact()
        {
            // L'IA empile 3 pions en colonne 0 → score simulé : 117
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 2);
            p.PlacerPion(0, 2);
            p.PlacerPion(0, 2);
            Assert.AreEqual(117, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_TroisPionsJoueurReel_Verticaux_ScoreExactNegatif()
        {
            // Le joueur réel empile 3 pions en colonne 0 (hors centre) → symétrie parfaite → -117
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            p.PlacerPion(0, 1);
            Assert.AreEqual(-117, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }

        // ── Alignement complet (victoire) ─────────────────────────────────────

        [TestMethod]
        public void Evaluer_QuatrePionsIA_Horizontaux_ScoreMaximal()
        {
            // L'IA aligne 4 pions horizontalement en ligne 5, colonnes 0-3
            // Chaque fenêtre contenant les 4 pions retourne int.MaxValue-100_000
            //  le score total est très grand  car il y a plusieurs fenêtres gagnantes
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 2);
            p.PlacerPion(1, 2);
            p.PlacerPion(2, 2);
            p.PlacerPion(3, 2);
            Assert.AreEqual(2147383770, EvaluateurHeuristique.Evaluer(p, 2));
        }

        [TestMethod]
        public void Evaluer_QuatrePionsIA_Verticaux_ScoreMaximal()
        {
            // L'IA empile 4 pions en colonne 0, lignes 2-5
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 2);
            p.PlacerPion(0, 2);
            p.PlacerPion(0, 2);
            p.PlacerPion(0, 2);
            Assert.IsGreaterThan(EvaluateurHeuristique.Evaluer(p, idMax: 2), 10000000000);
        }



        [TestMethod]
        public void EvalucoreMaximal()
        {
            // L'IA empile 4 pions en colonne 0, lignes 2-5
            var p = new Plateau(Config6x7());
            p.PlacerPion(1, 2);
            p.PlacerPion(1, 1);

            p.PlacerPion(2, 2);

            p.PlacerPion(3, 1);
            p.PlacerPion(3, 2);
            p.PlacerPion(3, 2);

            p.PlacerPion(4, 1);
            p.PlacerPion(4, 1);
            p.PlacerPion(4, 1);

            p.PlacerPion(4, 2);
            p.PlacerPion(2, 2);

            Assert.IsGreaterThan(EvaluateurHeuristique.Evaluer(p, idMax: 2), 10000000000);


        }



        // ── Symétrie ─────────────────────────────────────────────────────────

        [TestMethod]
        public void Evaluer_SymetrieParfaite_HorsCentre()
        {
            // Même configuration en colonne 0 (hors centre) pour l'IA et le joueur réel
            // → les scores doivent être strictement opposés (pas de bonus centre impliqué)
            var pIA = new Plateau(Config6x7());
            pIA.PlacerPion(0, 2);
            pIA.PlacerPion(0, 2);

            var pJoueurReel = new Plateau(Config6x7());
            pJoueurReel.PlacerPion(0, 1);
            pJoueurReel.PlacerPion(0, 1);

            Assert.AreEqual(EvaluateurHeuristique.Evaluer(pIA, idMax: 2),
                           -EvaluateurHeuristique.Evaluer(pJoueurReel, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_SymetrieBriseeParBonusCentre()
        {
            // L'IA en col 3 reçoit +3 bonus centre, le joueur réel en col 3 ne le reçoit pas
            // → scoreIA + scoreJoueurReel = 3 (le bonus centre)
            var pIA = new Plateau(Config6x7());
            pIA.PlacerPion(3, 2);

            var pJoueurReel = new Plateau(Config6x7());
            pJoueurReel.PlacerPion(3, 1);

            int scoreIA = EvaluateurHeuristique.Evaluer(pIA, idMax: 2);
            int scoreJoueurReel = EvaluateurHeuristique.Evaluer(pJoueurReel, idMax: 2);

            Assert.AreNotEqual(scoreIA, -scoreJoueurReel);
            Assert.AreEqual(3, scoreIA + scoreJoueurReel);
        }


        // ── Fenêtre bloquée ───────────────────────────────────────────────────

        [TestMethod]
        public void Evaluer_FenetreBloquee_MoinsAvantageuxPourIAQueFenetrePure()
        {
            // L'IA seule en col 0 est mieux que l'IA en col 0 avec le joueur réel en col 1
            var pPur = new Plateau(Config6x7());
            pPur.PlacerPion(0, 2); // IA seule

            var pBloque = new Plateau(Config6x7());
            pBloque.PlacerPion(0, 2); // IA
            pBloque.PlacerPion(1, 1); // joueur réel bloque

            Assert.IsGreaterThan(EvaluateurHeuristique.Evaluer(pBloque, idMax: 2), EvaluateurHeuristique.Evaluer(pPur, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_IaEtJoueurReel_MemesFenetres_ScoreExact()
        {
            // IA en col 0, joueur réel en col 1 → fenêtre [0-3] bloquée → score simulé : -1
            var p = new Plateau(Config6x7());
            p.PlacerPion(0, 2); // IA
            p.PlacerPion(1, 1); // joueur réel
            Assert.AreEqual(-1, EvaluateurHeuristique.Evaluer(p, idMax: 2));
        }


        // ── Monotonie ────────────────────────────────────────────────────────

        [TestMethod]
        public void Evaluer_PlusDeIA_MeilleurScore()
        {
            // Deux pions IA empilés doivent donner un meilleur score qu'un seul
            var p1 = new Plateau(Config6x7());
            p1.PlacerPion(0, 2);

            var p2 = new Plateau(Config6x7());
            p2.PlacerPion(0, 2);
            p2.PlacerPion(0, 2);

            Assert.IsGreaterThan(EvaluateurHeuristique.Evaluer(p1, idMax: 2), EvaluateurHeuristique.Evaluer(p2, idMax: 2));
        }

        [TestMethod]
        public void Evaluer_TroisPionsIAVaut100x_PlusDUn()
        {
            // 3 pions IA alignés doivent valoir bien plus que 1 pion seul
            var p1 = new Plateau(Config6x7());
            p1.PlacerPion(0, 2);
            int scoreUnPion = EvaluateurHeuristique.Evaluer(p1, idMax: 2);

            var p3 = new Plateau(Config6x7());
            p3.PlacerPion(0, 2);
            p3.PlacerPion(0, 2);
            p3.PlacerPion(0, 2);
            int scoreTroisPions = EvaluateurHeuristique.Evaluer(p3, idMax: 2);

            Assert.IsGreaterThan(scoreUnPion, scoreTroisPions);
        }
    }
}