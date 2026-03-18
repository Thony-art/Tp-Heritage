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

    // Getters / Setters
    public int Numero { get => numero; set => numero = value; }
    public string Nom { get => nom; set => nom = value; }
    public double Solde { get => solde; set => solde = value; }
    public double TauxInteret { get => tauxInteret; set => tauxInteret = value; }
    public DateTime DateOuverture { get => dateOuverture; set => dateOuverture = value; }

    // Méthodes
    public void Crediter(double montant)
    {
        solde += montant;
    }

    public void Debiter(double montant)
    {
        if (solde - montant >= 0)
        {
            solde -= montant;
        }
        else
        {
            Console.WriteLine("Débit refusé : solde insuffisant");
        }
    }

    public void Afficher()
    {
        Console.WriteLine($"Compte Epargne - Numéro: {numero}, Nom: {nom}, Solde: {solde}, Taux: {tauxInteret}, Date: {dateOuverture.ToShortDateString()}");
    }
}