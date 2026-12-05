namespace BlazorAppMagic.Models.Heroes;

/// <summary>
/// Classe de base commune à tous les héros (Mage, Guerrier, Archer, Voleur)
/// Gère la vie, le sac de pièces et définit les attaques que chaque héros doit implémenter
/// </summary>
public abstract class Hero
{
    public string Nom { get; }
    public int PointsDeVieMax { get; }
    public int PointsDeVie { get; protected set; }
    public int Pieces { get; protected set; }

    /// <summary>Nombre de cases parcourues à chaque déplacement (1 par défaut)</summary>
    public int Vitesse { get; protected set; } = 1;

    /// <summary>Nom de la compétence particulière du héros (affichage)</summary>
    public abstract string NomCompetence { get; }

    public bool EstVivant => PointsDeVie > 0;

    protected Hero(string nom, int pointsDeVieMax)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le héros doit avoir un nom.", nameof(nom));
        if (pointsDeVieMax <= 0)
            throw new ArgumentOutOfRangeException(nameof(pointsDeVieMax), "Les points de vie doivent être positifs.");

        Nom = nom;
        PointsDeVieMax = pointsDeVieMax;
        PointsDeVie = pointsDeVieMax;
    }

    /// <summary>Attaque de base du héros. Retourne les dégâts infligés</summary>
    public abstract int Attaquer();

    /// <summary>Utilise la compétence particulière du héros. Retourne un message décrivant l'effet</summary>
    public abstract string UtiliserCompetence();

    public virtual void RecevoirDegats(int degats)
    {
        if (degats < 0) degats = 0;
        PointsDeVie = Math.Max(0, PointsDeVie - degats);
    }

    public void Soigner(int quantite)
    {
        if (quantite <= 0 || !EstVivant) return;
        PointsDeVie = Math.Min(PointsDeVieMax, PointsDeVie + quantite);
    }

    /// <summary>Ajoute des pièces au sac, virtuelle pour permettre des bonus selon le héros</summary>
    public virtual void AjouterPieces(int montant)
    {
        if (montant <= 0) return;
        Pieces += montant;
    }

    public override string ToString() => $"{Nom} ({GetType().Name}) - PV {PointsDeVie}/{PointsDeVieMax} - {Pieces} pièces";
}
