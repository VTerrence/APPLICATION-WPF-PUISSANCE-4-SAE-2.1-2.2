using System.IO;
using System.Text.Json;

namespace BackEndPuissance4
{
    /// <summary>
    /// Assure la persistance d'une session de jeu : sérialise et désérialise
    /// l'état complet d'une <see cref="Partie"/> dans un fichier JSON.
    /// Utilise des DTOs internes car <see cref="Partie"/> contient des délégués
    /// et des classes abstraites non sérialisables directement.
    /// </summary>
    public class GestionnaireSauvegarde
    {
        private string _nomSauvegarde;
        private Partie? _sauvegarde;

        /// <summary>Nom (sans extension) de la dernière sauvegarde effectuée ou chargée.</summary>
        public string NomSauvegarde => _nomSauvegarde;

        /// <summary>Référence vers la dernière <see cref="Partie"/> sauvegardée ou chargée.</summary>
        public Partie? Sauvegarde => _sauvegarde;

        /// <summary>Initialise le gestionnaire sans sauvegarde active.</summary>
        public GestionnaireSauvegarde()
        {
            _nomSauvegarde = string.Empty;
            _sauvegarde    = null;
        }

        // ── Méthodes publiques ────────────────────────────────────────────────

        /// <summary>
        /// Extrait l'état de <paramref name="sessionActuelle"/>, le sérialise en JSON
        /// et l'écrit dans <paramref name="nomSauvegarde"/>.json dans le répertoire courant.
        /// </summary>
        /// <param name="sessionActuelle">Partie dont l'état doit être persisté.</param>
        /// <param name="nomSauvegarde">Nom du fichier de sauvegarde (sans extension).</param>
        public void Sauvegarder(Partie sessionActuelle, string nomSauvegarde)
        {
            _sauvegarde    = sessionActuelle;
            _nomSauvegarde = nomSauvegarde;

            PartieData data = ExtraireData(sessionActuelle);
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(nomSauvegarde + ".json", json);
        }

        /// <summary>
        /// Lit <paramref name="fichier"/>, désérialise le JSON et retourne
        /// une <see cref="Partie"/> dont l'état correspond à la sauvegarde.
        /// Les délégués UI doivent être rebanchés par l'appelant avant de relancer <c>BoucleDeJeu</c>.
        /// </summary>
        /// <param name="fichier">Chemin vers le fichier JSON (avec extension).</param>
        /// <returns>Instance de <see cref="Partie"/> prête à reprendre.</returns>
        /// <exception cref="FileNotFoundException">Le fichier est introuvable.</exception>
        /// <exception cref="InvalidDataException">Le JSON est invalide ou corrompu.</exception>
        public Partie Charger(string fichier)
        {
            if (!File.Exists(fichier))
                throw new FileNotFoundException($"Fichier de sauvegarde introuvable : {fichier}");

            string json;
            try   { json = File.ReadAllText(fichier); }
            catch (IOException ex) { throw new IOException($"Impossible de lire : {fichier}", ex); }

            PartieData data;
            try
            {
                data = JsonSerializer.Deserialize<PartieData>(json)
                    ?? throw new InvalidDataException($"Fichier vide ou null : {fichier}");
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"JSON invalide dans : {fichier}", ex);
            }

            Partie partie = ReconstruirePartie(data);
            _sauvegarde    = partie;
            _nomSauvegarde = Path.GetFileNameWithoutExtension(fichier);
            return partie;
        }

        // ── Extraction ────────────────────────────────────────────────────────

        // Convertit une Partie en DTO sérialisable.
        private PartieData ExtraireData(Partie p)
        {
            Configuration cfg = p.LePlateau.Config;
            ConfigData configData = new(
                cfg.NbLignes, cfg.NbColonnes, cfg.NbAligner,
                cfg.TempsLimiteParTour, cfg.ChronoActif, cfg.DifficulteIA);

            // GetType() appelle Joueur.GetType() → retourne 0 (réel) ou 1 (IA)
            JoueurData[] joueursData = p.Joueurs
                .Select(j => new JoueurData(j.Id, j.NbPoints, j.GetType()))
                .ToArray();

            // Conversion int[,] → int[][] (System.Text.Json ne supporte pas les tableaux 2D)
            int rows = cfg.NbLignes, cols = cfg.NbColonnes;
            int[][] grille = new int[rows][];
            for (int l = 0; l < rows; l++)
            {
                grille[l] = new int[cols];
                for (int c = 0; c < cols; c++)
                    grille[l][c] = p.LePlateau.Grille[l, c];
            }

            return new PartieData(
                configData, joueursData,
                new PlateauData(grille, p.LePlateau.NbPionsPoses),
                p.IndexJoueurCourant, p.DoitSauvegarder);
        }

        // ── Reconstruction ────────────────────────────────────────────────────

        // Reconstruit une Partie à partir d'un DTO désérialisé.
        private Partie ReconstruirePartie(PartieData data)
        {
            Configuration config = new(
                data.Config.NbLignes, data.Config.NbColonnes, data.Config.NbAligner,
                data.Config.TempsLimiteParTour, data.Config.ChronoActif, data.Config.DifficulteIA)
            {
                TypeJoueur1 = data.Joueurs[0].Type == 0 ? TypeJoueur.Humain : TypeJoueur.IA,
                TypeJoueur2 = data.Joueurs[1].Type == 0 ? TypeJoueur.Humain : TypeJoueur.IA
            };

            Partie partie = new(config);
            partie.LancerSession();

            // Restaure les scores (sans passer par AjouterPoint())
            for (int i = 0; i < 2; i++)
                partie.Joueurs[i].RestaurerPoints(data.Joueurs[i].NbPoints);

            // Conversion int[][] → int[,] puis restauration du plateau
            int rows = config.NbLignes, cols = config.NbColonnes;
            int[,] grille = new int[rows, cols];
            for (int l = 0; l < rows; l++)
                for (int c = 0; c < cols; c++)
                    grille[l, c] = data.Plateau.Grille[l][c];

            partie.LePlateau.RestaurerEtat(grille, data.Plateau.NbPionsPoses);
            partie.RestaurerIndexJoueur(data.IndexJoueurCourant);

            return partie;
        }

        // ── DTOs (Data Transfer Objects) ──────────────────────────────────────

        private record ConfigData(
            int NbLignes, int NbColonnes, int NbAligner,
            int TempsLimiteParTour, bool ChronoActif, int DifficulteIA);

        private record JoueurData(int Id, int NbPoints, int Type);

        private record PlateauData(int[][] Grille, int NbPionsPoses);

        private record PartieData(
            ConfigData Config, JoueurData[] Joueurs, PlateauData Plateau,
            int IndexJoueurCourant, bool DoitSauvegarder);
    }
}
