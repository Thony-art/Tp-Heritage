using System;

public class CompteEpargne : Compte
{
    private double tauxInteret;
    private DateTime dateOuverture;

    // Constructeur
    public CompteEpargne(int numero, string nom, double solde, double tauxInteret, DateTime dateOuverture)
        : base(numero, nom, solde) // initialisation des attributs communs
    {
        this.tauxInteret = tauxInteret;
        this.dateOuverture = dateOuverture;
    }

    // Getters spécifiques
    public double GetTauxInteret() => tauxInteret;
    public DateTime GetDateOuverture() => dateOuverture;

    // Méthode Debiter surchargée (pas de solde négatif)
    public new void Debiter(double montant)
    {
        if (montant > 0 && GetSolde() >= montant)
        {
            SetSolde(GetSolde() - montant);
        }
        else
        {
            Console.WriteLine("Débit refusé : solde insuffisant");
        }
    }

    // Méthode Afficher surchargée pour inclure les infos spécifiques
    public new void Afficher()
    {
        Console.WriteLine($"Compte Epargne - Numéro: {GetNumero()}, Nom: {GetNom()}, Solde: {GetSolde()}, Taux: {tauxInteret}, Date ouverture: {dateOuverture.ToShortDateString()}");
    }
}