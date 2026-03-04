using System.Collections.Generic;
using System;

namespace stucture_et_listes
{
    class Program
    {
        struct Livre
        {
            public string Titre;
            public string Auteur;
            public int Annee;
            public int Pages;
            public bool EstDisponible;
        }

        static Livre CreeLivre(string titre, string auteur, int annee, int pages, bool estDisponible)
        {
            Livre livre = new Livre();
            livre.Titre = titre;
            livre.Auteur = auteur;
            livre.Annee = annee;
            livre.Pages = pages;
            livre.EstDisponible = estDisponible;

            return livre;
        }

        static List<Livre> ModifierLivreEstDisponible(List<Livre> bibliotheque, Livre livreAModifier, bool newValue)
        {
            int indexAModifier = 0;
            Livre livreRemplacement = new Livre();
            foreach (Livre livre in bibliotheque)
            {
                if (livre.Titre == livreAModifier.Titre)
                {
                    livreRemplacement.Titre = livre.Titre;
                    livreRemplacement.Auteur = livre.Auteur;
                    livreRemplacement.Annee = livre.Annee;
                    livreRemplacement.Pages = livre.Pages;
                    livreRemplacement.EstDisponible = newValue;

                    indexAModifier = bibliotheque.IndexOf(livre);
                }
            }

            bibliotheque[indexAModifier] = livreRemplacement;
            return bibliotheque;
        }

        static void AfficherLivre(Livre livre)
        {
            Console.WriteLine("-------- détail du livre --------------");
            Console.WriteLine($"titre | {livre.Titre}\nauteur | {livre.Auteur}\nannee | {livre.Annee}\npages | {livre.Pages}");
            Console.WriteLine("---------------------------------------");
        }

        static List<Livre> chercherLivres(List<Livre> bibliotheque, string titre)
        {
            List<Livre> result = new List<Livre>();
            foreach (Livre livre in bibliotheque)
            {
                if (livre.Titre == titre)
                {
                    result.Add(livre);
                }
            }
            return result;
        }

        static bool LivreExiste(List<Livre> bibliotheque, string titre)
        {
            bool result = false;
            foreach (Livre livre in bibliotheque)
            {
                if (livre.Titre == titre)
                {
                    result = true;
                }
            }

            return result;
        }

        static void rechercheLivre(List<Livre> bibliotheque)
        {
            string choix;
            Console.WriteLine("entrer le nom d'un livre : ");
            choix = Console.ReadLine();
            List<Livre> result = chercherLivres(bibliotheque, choix);
            Console.WriteLine("Voici les résultats pour votre titre de livre : ");
            if (result.Count == 0)
            {
                Console.WriteLine("livre introuvable");
            }
            else
            {
                foreach (Livre livre in result)
                {
                    AfficherLivre(livre);
                }
            }
            Console.WriteLine();
        }

        static List<Livre> AjouterLivreManuellement(List<Livre> bibliotheque)
        {
            Console.WriteLine("---- AJOUTER UN LIVRE : ----");
            Console.WriteLine("entrer un titre :");
            string titre = Console.ReadLine();
            Console.WriteLine("entrer un auteur :");
            string auteur = Console.ReadLine();
            Console.WriteLine("entrer une année de publication :");
            int annee = int.Parse(Console.ReadLine());
            Console.WriteLine("entrer un nombre de page :");
            int pages = int.Parse(Console.ReadLine());

            bibliotheque.Add(CreeLivre(titre, auteur, annee, pages, true));

            return bibliotheque;
        }

        static void Main(string[] args)
        {
            ///----- PARTIE 1 ------ ///

            // crée les 3 livres
            Livre livre1 = new Livre();
            livre1 = CreeLivre("rien du tout", "Tim", 2026, 122, true);

            Livre livre2 = new Livre();
            livre2 = CreeLivre("rien ici", "Alex", 2025, 1, false);

            Livre livre3 = new Livre();
            livre3 = CreeLivre("rien de ce côté", "Antoine", 2024, 9999, true);

            //afficher les 3 livres
            /*
            Console.WriteLine("liste de livres :");
            AfficherLivre(livre1);
            AfficherLivre(livre2);
            AfficherLivre(livre3);
            Console.WriteLine();
            */

            ///------ PARTIE 2 ------///

            List<Livre> bibliotheque = new List<Livre>();
            bibliotheque.Add(livre1);
            bibliotheque.Add(livre2);
            bibliotheque.Add(livre3);

            /*
            Console.WriteLine("liste de livres :");
            foreach (Livre livre in bibliotheque)
            {
                AfficherLivre(livre);
            }
            Console.WriteLine();

            ///------- PARTIE 3 -------///

            // affichage des livres dispo
            Console.WriteLine("livres disponibles :");
            foreach (Livre livre in bibliotheque)
            {
                if (livre.EstDisponible)
                {
                    AfficherLivre(livre);
                }
            }
            Console.WriteLine();

            // affichage des livres avec plus que 300 pages
            Console.WriteLine("livres avec plus de 300 pages :");
            foreach (Livre livre in bibliotheque)
            {
                if (livre.Pages > 300)
                {
                    AfficherLivre(livre);
                }
            }
            Console.WriteLine();

            // affichage des livres publié après 2000
            Console.WriteLine("livre sortie après 2000:");
            foreach (Livre livre in bibliotheque)
            {
                if (livre.Annee > 2000)
                {
                    AfficherLivre(livre);
                }
            }
            Console.WriteLine();

            ///-------- PARTIE 4 --------///

            // compter les pages
            int nbPages = 0;
            foreach (Livre livre in bibliotheque)
            {
                nbPages = nbPages + livre.Pages;
            }
            Console.WriteLine("nombre de pages total :");
            Console.WriteLine(nbPages);
            Console.WriteLine();

            // compter les livres dispo
            int nbLivresDispo = 0;
            foreach (Livre livre in bibliotheque)
            {
                if (livre.EstDisponible)
                {
                    nbLivresDispo++;
                }
            }
            Console.WriteLine("nombre de livres disponibles :");
            Console.WriteLine(nbLivresDispo);
            Console.WriteLine();

            /// --------- PARTIE 5 --------///

            rechercheLivre(bibliotheque);

            /// ----------- PARTIE 6 ----------///

            string choix;
            Console.WriteLine("entrer le nom d'un livre : ");
            choix = Console.ReadLine();

            if (LivreExiste(bibliotheque, choix))
            {
                foreach (Livre livre in chercherLivres(bibliotheque, choix))
                {
                    Console.WriteLine("livre emprinté");
                    ModifierLivreEstDisponible(bibliotheque, livre, false);
                }
            }
            else
            {
                Console.WriteLine("livre introuvable !");
            }

            /// -------------- PARTIE 7 ----------- ///

            bibliotheque = AjouterLivreManuellement(bibliotheque);
            */

            /// -------------- PARTIE 8 ----------- ///

            bool flag = true;
            while (flag)
            {
                Console.WriteLine("\n< bienvenue sur le menu >");
                Console.WriteLine("que voulez vous faire ?\n");
                Console.WriteLine("1 ) afficher tout les livres\n2 ) afficher uniquement les livres disponible\n3 ) rechercher un livre\n4 ) emprinté un livre\n5) ajouté un livre\n6 ) quitter");
                Console.WriteLine("\n\nentrer le numéro de votre choix ici :");
                int choix = int.Parse(Console.ReadLine());

                switch(choix)
                {
                    case 1:
                        Console.WriteLine("livres :");
                        foreach (Livre livre in bibliotheque)
                        {
                            AfficherLivre(livre);
                        }
                        Console.WriteLine();
                        break;
                    case 2:
                        Console.WriteLine("livres disponibles :");
                        foreach (Livre livre in bibliotheque)
                        {
                            if (livre.EstDisponible)
                            {
                                AfficherLivre(livre);
                            }
                        }
                        Console.WriteLine();
                        break;
                    case 3:
                        rechercheLivre(bibliotheque);
                        break;
                    case 4:
                        string autreChoix;
                        Console.WriteLine("entrer le nom d'un livre : ");
                        autreChoix = Console.ReadLine();

                        if (LivreExiste(bibliotheque, autreChoix))
                        {
                            foreach (Livre livre in chercherLivres(bibliotheque, autreChoix))
                            {
                                Console.WriteLine("livre emprinté");
                                ModifierLivreEstDisponible(bibliotheque, livre, false);
                            }
                        }
                        else
                        {
                            Console.WriteLine("livre introuvable !");
                        }
                        break;
                    case 5:
                        bibliotheque = AjouterLivreManuellement(bibliotheque);
                        break;
                    case 6:
                        flag = false;
                        break;
                }
            }
            Console.WriteLine("\nvous avez quitter le menu...");
        }
    }
}