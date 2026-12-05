namespace BlazorAppMagic.Models.Heroes;

// Le Guerrier possède deux fonctionnalités :
// 1. Il résiste mieux aux attaques.
// 2. Il peut effectuer une attaque puissante.

public class Guerrier : Hero
{
    public bool CoupPuissantActif { get; private set; }

    // Le guerrier commence avec 150 points de vie.
    public Guerrier(string nom) : base(nom, 150)
    {
        CoupPuissantActif = false;
    }

    public override string NomCompetence
    {
        get { return "Coup puissant"; }
    }

    // Attaque du guerrier.
    public override int Attaquer()
    {
        int degats = 25;

        if (CoupPuissantActif == true)
        {
            degats = degats * 2;
            CoupPuissantActif = false;
        }

        return degats;
    }

    // Active le coup puissant pour la prochaine attaque.
    public override string UtiliserCompetence()
    {
        CoupPuissantActif = true;

        return Nom + " prépare un coup puissant.";
    }

    // Le guerrier réduit les dégâts reçus de 25 %.
    public override void RecevoirDegats(int degats)
    {
        int degatsReduits = (int)(degats * 0.75);

        base.RecevoirDegats(degatsReduits);
    }
}