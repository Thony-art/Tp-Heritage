using System;

public class ComptePayant
{
    private int numero;
    private string nom;
    private double solde;
    private double commission;
    private int nombreOperations;

    // Constructeur
    public ComptePayant(int numero, string nom, double solde, double commission)
    {
        this.numero = numero;
        this.nom = nom;
        this.solde = solde;
        this.commission = commission;
        this.nombreOperations = 0;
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

    public double GetCommission()
    {
        return commission;
    }

    public int GetNombreOperations()
    {
        return nombreOperations;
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

    public void SetCommission(double commission)
    {
        this.commission = commission;
    }

    // Méthodes
    public void Crediter(double montant)
    {
        if (montant > 0)
        {
            solde += (montant - commission);
            nombreOperations++;
        }
        else
        {
            Console.WriteLine("Montant invalide");
        }
    }

    public void Debiter(double montant)
    {
        if (montant > 0 && solde >= (montant + commission))
        {
            solde -= (montant + commission);
            nombreOperations++;
        }
        else
        {
            Console.WriteLine("Débit refusé : solde insuffisant ou montant invalide");
        }
    }

    public void Afficher()
    {
        Console.WriteLine("Compte Payant - Numéro: " + numero +
                          ", Nom: " + nom +
                          ", Solde: " + solde +
                          ", Commission: " + commission);
    }

    public void AfficherNombreOperations()
    {
        Console.WriteLine("Nombre d'opérations : " + nombreOperations);
    }
}