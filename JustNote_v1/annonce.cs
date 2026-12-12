namespace JustNote_v1
{
    public class Annonce
    {
        public string Titre = "";
        public string Description = "";
        public double Lat;
        public double Lng;

        // Ce que la liste de gauche affiche : juste le titre
        public override string ToString()
        {
            return Titre;
        }

        // Le texte complet, affiché quand on clique sur un point rouge
        public string Detail()
        {
            return Titre + "\n\n" + Description + "\n\n" +
                   "Lat : " + Lat.ToString("F5") + "   Lng : " + Lng.ToString("F5");
        }
    }
}