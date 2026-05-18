namespace BackEndPuissance4
{
    /// <summary>
    /// Décompte le temps d'un tour joueur seconde par seconde.
    /// Si le chrono n'est pas utilisé, la classe <c>Partie</c> n'appelle pas <see cref="Lancer"/>.
    /// </summary>
    public class Chrono
    {
        private readonly int _dureeInitiale;
        private volatile int _dureeRestante;
        private volatile bool _estActif;
        private System.Threading.Timer? _timer;

        /// <summary>Durée restante en secondes, mise à jour par le thread interne.</summary>
        public int DureeRestante => _dureeRestante;

        /// <summary>Initialise le chrono avec la durée de tour définie dans la configuration.</summary>
        /// <param name="dureeInitiale">Durée d'un tour en secondes.</param>
        public Chrono(int dureeInitiale)
        {
            _dureeInitiale = dureeInitiale;
            _dureeRestante = dureeInitiale;
            _estActif      = false;
        }

        /// <summary>
        /// Démarre le décompte dans un thread dédié (une décrémentation par seconde).
        /// Appelée par <c>Partie</c> au début de chaque tour.
        /// </summary>
        public void Lancer()
        {
            _estActif = true;
            _timer = new System.Threading.Timer(_ =>
            {
                if (!_estActif) return;

                if (_dureeRestante > 0)
                    _dureeRestante--;
                else
                    Stopper();
            }, null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        }

        /// <summary>
        /// Arrête le décompte. Appelée dès que le joueur a validé son coup
        /// pour éviter que le temps ne s'écoule entre deux tours.
        /// </summary>
        public void Stopper()
        {
            _estActif = false;
            _timer?.Dispose();
            _timer = null;
        }

        /// <summary>
        /// Remet <see cref="DureeRestante"/> à <see cref="_dureeInitiale"/>.
        /// Appelée à chaque changement de joueur.
        /// </summary>
        public void Reset()
        {
            _dureeRestante = _dureeInitiale;
        }

        /// <summary>
        /// Indique si le temps imparti est écoulé.
        /// Quand <c>true</c>, <c>Partie</c> interrompt la saisie et place un pion aléatoire.
        /// </summary>
        /// <returns><c>true</c> si <see cref="DureeRestante"/> est inférieure ou égale à zéro.</returns>
        public bool EstEcoule()
        {
            return _dureeRestante <= 0;
        }
    }
}
