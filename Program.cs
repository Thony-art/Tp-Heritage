using System;

namespace tp2
{
    class Program
    {
        static void Main()
        {
            // 1️ Création des comptes
            Compte compteClassique = new Compte(20, "Farid", 1500);
            CompteEpargne compteEpargne = new CompteEpargne(21, "Gina", 1000, 0.03, new DateTime(2024, 1, 15));
            ComptePayant comptePayant = new ComptePayant(22, "Hugo", 700, 3);

            // 2️ Affichage initial
            Console.WriteLine("=== Comptes après création ===");
            compteClassique.Afficher();
            compteEpargne.Afficher();
            comptePayant.Afficher();

            // 3️ Opérations sur compte classique
            Console.WriteLine("\n=== Opérations compte classique ===");
            compteClassique.Crediter(200);
            compteClassique.Debiter(400);
            compteClassique.Afficher();

            // 4️ Opérations sur compte épargne
            Console.WriteLine("\n=== Opérations compte épargne ===");
            compteEpargne.Crediter(150);
            compteEpargne.Debiter(300);
            compteEpargne.Debiter(1000); // doit être refusé
            compteEpargne.Afficher();

            // 5️ Opérations sur compte payant
            Console.WriteLine("\n=== Opérations compte payant ===");
            comptePayant.Crediter(100);
            comptePayant.Debiter(200);
            comptePayant.Debiter(50);
            comptePayant.Afficher();
            comptePayant.AfficherNombreOperations();

            // 6️ Transferts
            Console.WriteLine("\n=== Transferts ===");
            compteClassique.Transferer(compteEpargne, 100);  // Farid → Gina
            compteEpargne.Transferer(comptePayant, 50);      // Gina → Hugo
            comptePayant.Transferer(compteClassique, 2000); // Hugo → Farid (refusé)

            // 7️ Affichage final
            Console.WriteLine("\n=== Comptes après transferts ===");
            compteClassique.Afficher();
            compteEpargne.Afficher();
            comptePayant.Afficher();
        }
    }
}