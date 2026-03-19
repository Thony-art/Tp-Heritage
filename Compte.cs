using System;

public class Compte
{
    private int numero;
    private string nom;
    private double solde;

    // Constructeur
    public Compte(int numero, string nom, double solde)
    {
        this.numero = numero;
        this.nom = nom;
        this.solde = solde;
    }

    // Getters
    public int GetNumero() => this.numero;
    public string GetNom() => this.nom;
    public double GetSolde() => this.solde;

    // Setters
    public void SetNumero(int numero) => this.numero = numero;
    public void SetNom(string nom) => this.nom = nom;
    public void SetSolde(double solde) => this.solde = solde;

    // Méthodes
    public void Crediter(double montant)
    {
        if (montant > 0)
            solde += montant;
        else
            Console.WriteLine("Montant invalide");
    }

    public virtual void Debiter(double montant)
    {
        solde -= montant; // découvert autorisé pour compte classique
    }

    public void Afficher()
    {
        Console.WriteLine($"Compte - Numéro: {numero}, Nom: {nom}, Solde: {solde}");
    }

    // Méthode de transfert
    public void Transferer(Compte destinataire, double montant)
    {
        if (destinataire == this)
        {
            Console.WriteLine("Impossible de transférer vers le même compte");
            return;
        }

        if (montant <= 0 || solde < montant)
        {
            Console.WriteLine("Transfert impossible : solde insuffisant ou montant invalide");
            return;
        }

        Debiter(montant);
        destinataire.Crediter(montant);
        Console.WriteLine($"Transfert de {montant} de {nom} vers {destinataire.GetNom()} effectué");
    }
}