using BackEndPuissance4;

namespace JoueurIA
{
    public class JoueuArtificiel : Joueur
    {
        public JoueuArtificiel(int id) : base(id, 1){}

        public override void JouerCoup(Plateau plateau)
        {
            Plateau plateauCopie = plateau.Copier();
        }

    }
}
