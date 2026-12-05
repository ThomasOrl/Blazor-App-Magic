namespace BlazorAppMagic.Models.Heroes;

// Le Mage : 2 fonctionnalités
// 1: Attaquer avec un sort lancé avec son bâton
// 2: Se régénérer quand il a perdu des points de vie
public class Mage : Hero
{
    // Constructeur : le mage commence avec 80 points de vie
    public Mage(string nom) : base(nom, 80)
    {
    }

    // Le nom de la compétence spéciale du mage
    public override string NomCompetence
    {
        get { return "Régénération"; }
    }

    // Fonctionnalité 1 : attaquer avec un sort au bâton (20 dégâts)
    public override int Attaquer()
    {
        int degats = 20;
        return degats;
    }

    // Fonctionnalité 2 : se régénérer de 20 points de vie
    // Ne fonctionne que si il a déja reçu des dégâts
    public override string UtiliserCompetence()
    {
        if (PointsDeVie == PointsDeVieMax)
        {
            return Nom + " n'a pas de dégâts, il n'a pas besoin de se régénérer.";
        }

        Soigner(20);

        return Nom + " se régénère. Il a maintenant " + PointsDeVie + " points de vie.";
    }
}
