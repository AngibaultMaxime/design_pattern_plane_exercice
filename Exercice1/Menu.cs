using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class Menu
    {
        private static GestionnaireVol vol;

        internal static void Init()
        {
            while (vol == null)
            {
                Console.WriteLine("Bienvenue au simulateur de Vol. Veuillez choisir une option:");
                Console.WriteLine("1. Trajet en avion.");
                Console.WriteLine("2. Trajet en helicoptere.");
                switch (Console.ReadLine())
                {
                    case "1":
                        vol = AvionInput();
                        break;
                    case "2":
                        vol = HelicoptereInput();
                        break;
                    default:
                        Console.WriteLine("L'option entree n'est pas valide");
                        break;
                }
            }
            MessageCreationVol();
            while (true)
            {
                CommandesAsync();
            }
        }

        private static GestionnaireVol AvionInput()
        {
            Console.WriteLine("CREATION AVION:");
            Console.WriteLine("Entrer le nom de l'avion:");
            string nomAvion = Console.ReadLine();
            Console.WriteLine("Entrer l'autonomie:");
            int autonomie = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Entrer l'altitude max:");
            int altitudeMax = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Entrer le nombre de passagers:");
            int nbPassagers = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Entrer le nombre de moteurs:");
            int nbMoteurs = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Entrer le nom du modele:");
            string modele = Console.ReadLine();
            return new GestionnaireVol(new Vol(nomAvion, autonomie, altitudeMax, nbPassagers, nbMoteurs, modele));
        }

        private static GestionnaireVol HelicoptereInput()
        {
            Console.WriteLine("CREATION HELICOPTERE:");
            Console.WriteLine("Entrer le nom de l'helicoptere:");
            string nomHelicoptere = Console.ReadLine();
            Console.WriteLine("Entrer l'autonomie:");
            int autonomie = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Entrer l'altitude max:");
            int altitudeMax = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Entrer le nombre de rotors:");
            int nbRotors = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Capacite vol stationnaire (o/n):");
            string stringUserVolStationnaire = Console.ReadLine();
            bool volStationnaire = false;
            if (stringUserVolStationnaire == "o") volStationnaire = true;
            else if (stringUserVolStationnaire == "n") volStationnaire = false;
            else
            {
                Console.WriteLine("Entree invalide, le vol stationnaire sera a 'false' par default.");
            }
            Console.WriteLine("Entrer le type:");
            string type = Console.ReadLine();
            return new GestionnaireVol(new Vol(nomHelicoptere, autonomie, altitudeMax, nbRotors, volStationnaire, type));
        }

        private static void MessageCreationVol()
        {
            Console.WriteLine("\nDetails du vol:");
            Console.WriteLine("Ville de depart: " + vol.GetVol().GetVilleDepart().GetNom());
            Console.WriteLine("Ville d'arrivee: " + vol.GetVol().GetVilleArrive().ToString());
            Console.WriteLine("Distance totale: " + vol.GetVol().GetDistanceTotale());
        }

        private static async Task CommandesAsync()
        {
            Console.WriteLine("\nCOMMANDES:");
            Console.WriteLine("1. Demarrer/eteindre moteur.");
            Console.WriteLine("2. Decoller.");
            Console.WriteLine("3. Augmenter altitude.");
            Console.WriteLine("4. Diminuer altitude / aterrir.");
            Console.WriteLine("5. Augmenter vitesse.");
            Console.WriteLine("6. Diminuer vitesse.");
            Console.WriteLine("7. Activer/desactiver mode atterrissage.");
            Console.WriteLine("8. Ravitailler.");
            Console.WriteLine("9. Reparer le vehicule.");
            Console.WriteLine("10. Afficher l'etat du vehicule.");
            Console.WriteLine("11. Afficher la boite noire.");
            Console.WriteLine("12. Pilote automatique jusqu'a destination.");
            Console.WriteLine("0. Quitter la simulation.");

            switch (Console.ReadLine()) 
            {
                case "1":
                    vol.SwitchMoteur();
                    break;
                case "2":
                    vol.Decoller();
                    break;
                case "3":
                    vol.AugmenterAltitude(); 
                    break;
                case "4":
                    vol.DiminuerAltitude();
                    break;
                case "5":
                    vol.AugmenterVitesse();
                    break;
                case "6":
                    vol.DiminuerVitesse();
                    break;
                case "7":
                    vol.SwitchModeAtterrissage();
                    break;
                case "8":
                    vol.Ravitailler();
                    break;
                case "9":
                    vol.Reparer();
                    break;
                case "10":
                    vol.AfficherEtat();
                    break;
                case "11":
                    vol.GetVol().GetVehicule().GetHistory().DisplayAllMementos();
                    break;
                case "12":
                    Console.WriteLine("Pilote automatique active.");
                    await vol.PiloteAutomatiqueAsync();
                    break;
                case "0":
                    vol.GetVol().Quitter();
                    break;
                default:
                    Console.WriteLine("ERREUR. Commande inconnue.");
                    break;
            }
        }
    }
}
