namespace BlazorAppMagic.Models.Heroes;

// L'Archer possède deux fonctionnalités :
// 1. Il peut attaquer à distance.
// 2. Il peut effectuer un tir critique.

public class Archer : Hero
{
    public int Portee { get; private set; }
    public bool TirCritiqueActif { get; private set; }

    // L'archer commence avec 100 points de vie.
    public Archer(string nom) : base(nom, 100)
    {
        Portee = 3;
        TirCritiqueActif = false;
    }

    public override string NomCompetence
    {
        get { return "Tir critique"; }
    }

    // Attaque de l'archer.
    public override int Attaquer()
    {
        int degats = 20;

        if (TirCritiqueActif == true)
        {
            degats = degats * 3;
            TirCritiqueActif = false;
        }

        return degats;
    }

    // Prépare un tir critique pour la prochaine attaque.
    public override string UtiliserCompetence()
    {
        TirCritiqueActif = true;

        return Nom + " prépare un tir critique.";
    }
}