namespace BlazorAppMagic.Models.Heroes;

// Le Voleur : il a 2 fonctionnalités
// 1. Il bouge plus vite que les autres héros (2 cases au lieu de 1)
// 2. Il peut se rendre invisible pour esquiver la prochaine attaque
public class Voleur : Hero
{
    // Vrai si le voleur est invisible (il esquivera la prochaine attaque)
    public bool EstInvisible { get; set; }

    // Constructeur : le voleur commence avec 100 points de vie
    public Voleur(string nom) : base(nom, 100)
    {
        // Fonctionnalité 1 : le voleur avance de 2 cases à chaque déplacement
        // (les autres héros avancent de 1 case)
        Vitesse = 2;

        EstInvisible = false;
    }

    // Le nom de la compétence spéciale du voleur
    public override string NomCompetence
    {
        get { return "Invisibilité"; }
    }

    // Attaque simple du voleur : un coup de dague de 15 dégâts
    // (obligatoire car tous les héros doivent pouvoir attaquer)
    public override int Attaquer()
    {
        int degats = 15;
        return degats;
    }

    // Fonctionnalité 2 : le voleur devient invisible
    public override string UtiliserCompetence()
    {
        EstInvisible = true;
        return Nom + " devient invisible. Il esquivera la prochaine attaque.";
    }

    // Quand le voleur reçoit des dégâts
    public override void RecevoirDegats(int degats)
    {
        if (EstInvisible == true)
        {
            // Il est invisible : l'attaque le rate et il redevient visible
            EstInvisible = false;
        }
        else
        {
            // Il est visible : il perd de la vie normalement
            base.RecevoirDegats(degats);
        }
    }
}
