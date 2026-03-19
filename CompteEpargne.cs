using System;

public class CompteEpargne
{
    private int numero;
    private string nom;
    private double solde;
    private double tauxInteret;
    private DateTime dateOuverture;

    // Constructeur
    public CompteEpargne(int numero, string nom, double solde, double tauxInteret, DateTime dateOuverture)
    {
        this.numero = numero;
        this.nom = nom;
        this.solde = solde;
        this.tauxInteret = tauxInteret;
        this.dateOuverture = dateOuverture;
    }

    // Getters
    public int GetNumero()
    {
        return numero;
    }

    public string GetNom()
    {
        return nom;
    }

    public double GetSolde()
    {
        return solde;
    }

    public double GetTauxInteret()
    {
        return tauxInteret;
    }

    public DateTime GetDateOuverture()
    {
        return dateOuverture;
    }

    // Setters
    public void SetNumero(int numero)
    {
        this.numero = numero;
    }

    public void SetNom(string nom)
    {
        this.nom = nom;
    }

    public void SetSolde(double solde)
    {
        this.solde = solde;
    }

    public void SetTauxInteret(double tauxInteret)
    {
        this.tauxInteret = tauxInteret;
    }

    public void SetDateOuverture(DateTime dateOuverture)
    {
        this.dateOuverture = dateOuverture;
    }

    // Méthodes
    public void Crediter(double montant)
    {
        if (montant > 0)
        {
            solde += montant;
        }
        else
        {
            Console.WriteLine("Montant invalide");
        }
    }

    public void Debiter(double montant)
    {
        if (montant > 0 && solde >= montant)
        {
            solde -= montant;
        }
        else
        {
            Console.WriteLine("Débit refusé : solde insuffisant ou montant invalide");
        }
    }

    public void Afficher()
    {
        Console.WriteLine("Compte Epargne - Numéro: " + numero +
                          ", Nom: " + nom +
                          ", Solde: " + solde +
                          ", Taux: " + tauxInteret +
                          ", Date: " + dateOuverture.ToShortDateString());
    }
}