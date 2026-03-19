using System;

public class ComptePayant : Compte
{
    private double commission;
    private int nombreOperations;

    // Constructeur
    public ComptePayant(int numero, string nom, double solde, double commission)
        : base(numero, nom, solde)
    {
        this.commission = commission;
        this.nombreOperations = 0;
    }

    // Getter pour commission et nombreOperations
    public double GetCommission() => commission;
    public int GetNombreOperations() => nombreOperations;

    // Setter pour commission
    public void SetCommission(double commission) => this.commission = commission;

    // Méthodes spécifiques
    public new void Crediter(double montant)
    {
        if (montant > 0)
        {
            SetSolde(GetSolde() + montant - commission);
            nombreOperations++;
        }
        else
        {
            Console.WriteLine("Montant invalide");
        }
    }

    public new void Debiter(double montant)
    {
        if (montant > 0 && GetSolde() >= montant + commission)
        {
            SetSolde(GetSolde() - (montant + commission));
            nombreOperations++;
        }
        else
        {
            Console.WriteLine("Débit refusé : solde insuffisant ou montant invalide");
        }
    }

    public new void Afficher()
    {
        Console.WriteLine($"Compte Payant - Numéro: {GetNumero()}, Nom: {GetNom()}, Solde: {GetSolde()}, Commission: {commission}");
    }

    public void AfficherNombreOperations()
    {
        Console.WriteLine("Nombre d'opérations : " + nombreOperations);
    }
}