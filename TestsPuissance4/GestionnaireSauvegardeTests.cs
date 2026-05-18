using System.IO;
using BackEndPuissance4;
using Xunit;

namespace TestsPuissance4
{
    public class GestionnaireSauvegardeTests : IDisposable
    {
        // Tous les fichiers temporaires créés pendant les tests
        private readonly List<string> _fichiersTmp = new();

        private string FichierTemp(string nom)
        {
            string chemin = Path.Combine(Path.GetTempPath(), nom);
            _fichiersTmp.Add(chemin);
            return chemin;
        }

        public void Dispose()
        {
            foreach (string f in _fichiersTmp)
                if (File.Exists(f)) File.Delete(f);
        }

        private static Partie CreerPartieAvecEtat()
        {
            var config = new Configuration(6, 7, 4, 30, false, 2);
            var partie = new Partie(config);
            partie.LancerSession();
            return partie;
        }

        // ── Sauvegarder ───────────────────────────────────────────────────────

        [Fact]
        public void Sauvegarder_CreeLeFichierJSON()
        {
            var partie = CreerPartieAvecEtat();
            var gest   = new GestionnaireSauvegarde();
            string nomSanExt = FichierTemp("sauvegarde_creation_test");

            gest.Sauvegarder(partie, nomSanExt);

            Assert.True(File.Exists(nomSanExt + ".json"));
        }

        [Fact]
        public void Sauvegarder_MetAJourNomSauvegarde()
        {
            var partie = CreerPartieAvecEtat();
            var gest   = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_nom_test");

            gest.Sauvegarder(partie, nom);

            Assert.Equal(nom, gest.NomSauvegarde);
        }

        [Fact]
        public void Sauvegarder_MetAJourReferenceSauvegarde()
        {
            var partie = CreerPartieAvecEtat();
            var gest   = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_ref_test");

            gest.Sauvegarder(partie, nom);

            Assert.Same(partie, gest.Sauvegarde);
        }

        [Fact]
        public void Sauvegarder_ProduiseDuJSONValide()
        {
            var partie = CreerPartieAvecEtat();
            var gest   = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_json_test");

            gest.Sauvegarder(partie, nom);

            string contenu = File.ReadAllText(nom + ".json");
            Assert.Contains("NbLignes", contenu);
            Assert.Contains("NbColonnes", contenu);
            Assert.Contains("Joueurs", contenu);
            Assert.Contains("Plateau", contenu);
        }

        // ── Charger ───────────────────────────────────────────────────────────

        [Fact]
        public void Charger_FichierInexistant_LanceFileNotFoundException()
        {
            var gest = new GestionnaireSauvegarde();
            Assert.Throws<FileNotFoundException>(() => gest.Charger("fichier_qui_nexiste_pas.json"));
        }

        [Fact]
        public void Charger_JSONInvalide_LanceInvalidDataException()
        {
            string tmp = FichierTemp("json_invalide.json");
            File.WriteAllText(tmp, "ce texte n'est pas du JSON !!!");
            var gest = new GestionnaireSauvegarde();

            Assert.Throws<InvalidDataException>(() => gest.Charger(tmp));
        }

        [Fact]
        public void Charger_JSONNull_LanceInvalidDataException()
        {
            string tmp = FichierTemp("json_null.json");
            File.WriteAllText(tmp, "null");
            var gest = new GestionnaireSauvegarde();

            Assert.Throws<InvalidDataException>(() => gest.Charger(tmp));
        }

        [Fact]
        public void SauvegarderEtCharger_RestaureLaConfiguration()
        {
            var config = new Configuration(5, 6, 3, 45, false, 3);
            var partie = new Partie(config);
            partie.LancerSession();
            var gest = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_config_test");

            gest.Sauvegarder(partie, nom);
            Partie restauree = gest.Charger(nom + ".json");

            Assert.Equal(5, restauree.LePlateau.Config.NbLignes);
            Assert.Equal(6, restauree.LePlateau.Config.NbColonnes);
            Assert.Equal(3, restauree.LePlateau.Config.NbAligner);
            Assert.Equal(45, restauree.LePlateau.Config.TempsLimiteParTour);
            Assert.Equal(3, restauree.LePlateau.Config.DifficulteIA);
        }

        [Fact]
        public void SauvegarderEtCharger_RestaureLesScores()
        {
            var partie = CreerPartieAvecEtat();
            partie.NotifierFinManche = _ => { };
            partie.FinirManche(0); // J1 +1
            partie.FinirManche(0); // J1 +1
            partie.FinirManche(1); // J2 +1

            var gest = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_scores_test");

            gest.Sauvegarder(partie, nom);
            Partie restauree = gest.Charger(nom + ".json");

            Assert.Equal(2, restauree.Joueurs[0].NbPoints);
            Assert.Equal(1, restauree.Joueurs[1].NbPoints);
        }

        [Fact]
        public void SauvegarderEtCharger_RestaureLEtatDuPlateau()
        {
            var partie = CreerPartieAvecEtat();
            partie.LePlateau.PlacerPion(2, 1); // J1 en col 2
            partie.LePlateau.PlacerPion(4, 2); // J2 en col 4

            var gest = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_plateau_test");

            gest.Sauvegarder(partie, nom);
            Partie restauree = gest.Charger(nom + ".json");

            Assert.Equal(2, restauree.LePlateau.NbPionsPoses);
            Assert.Equal(1, restauree.LePlateau.Grille[5, 2]);
            Assert.Equal(2, restauree.LePlateau.Grille[5, 4]);
        }

        [Fact]
        public void SauvegarderEtCharger_RestaurelIndexJoueur()
        {
            var partie = CreerPartieAvecEtat();
            partie.RestaurerIndexJoueur(1); // simuler que c'est au tour de J2

            var gest = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_index_test");

            gest.Sauvegarder(partie, nom);
            Partie restauree = gest.Charger(nom + ".json");

            Assert.Equal(1, restauree.IndexJoueurCourant);
        }

        [Fact]
        public void Charger_MetAJourNomEtReference()
        {
            var partie = CreerPartieAvecEtat();
            var gest   = new GestionnaireSauvegarde();
            string nom = FichierTemp("sauvegarde_meta_test");

            gest.Sauvegarder(partie, nom);
            Partie restauree = gest.Charger(nom + ".json");

            Assert.Equal("sauvegarde_meta_test", gest.NomSauvegarde);
            Assert.Same(restauree, gest.Sauvegarde);
        }
    }
}
