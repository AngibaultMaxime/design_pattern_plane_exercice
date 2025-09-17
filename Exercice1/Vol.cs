using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Threading;
using Timer = System.Threading.Timer;

namespace Exercice1
{
    class Vol
    {
        private Vehicule vehicule;
        private Ville villeDepart;
        private NomVille villeArrivee;
        private Meteo meteo;
        private static Random random = new Random();

        internal static System.Threading.Timer timer;
        private int compteurVehicule;
        private int compteurMeteo;

        private NomVille GetRandomNomVille()
        {
            // Il faut un array car Enum.GetValues() retourne un Array
            Array nomVilles = Enum.GetValues(typeof(NomVille));
            return (NomVille)nomVilles.GetValue(random.Next(nomVilles.Length));
        } 

        // Constructeur avion
        internal Vol(string nomVehicule, int autonomie, int altitudeMax, int nbPassagers, int nbMoteurs, string modele)
        {
            this.vehicule = VehiculeFactory.GetVehicule(nomVehicule, autonomie, altitudeMax, nbPassagers, nbMoteurs, modele);
            this.villeDepart = new Ville(GetRandomNomVille());
            do
            {
                this.villeArrivee = GetRandomNomVille();
            } while (villeDepart.GetNom() == villeArrivee.ToString());
            this.meteo = new Meteo();
            timer = new Timer(CallBack, null, Timeout.Infinite, 1000);
            compteurMeteo = 0;
            compteurVehicule = 0; 
        }

        // Constructeur helicoptere
        internal Vol(string nomVehicule, int autonomie, int altitudeMax, int nbRotors, bool capaciteVolStationnaire, string type)
        {
            this.vehicule = VehiculeFactory.GetVehicule(nomVehicule, autonomie, altitudeMax, nbRotors, capaciteVolStationnaire, type);
            this.villeDepart = new Ville(GetRandomNomVille());
            do
            {
                this.villeArrivee = GetRandomNomVille();
            } while (villeDepart.GetNom() == villeArrivee.ToString());
            this.meteo = new Meteo();
            this.meteo.SetTempsMeteo((TempsMeteo)random.Next(Enum.GetNames(typeof(TempsMeteo)).Length));
            timer = new Timer(CallBack, null, Timeout.Infinite, 1000);
            compteurMeteo = 0;
            compteurVehicule = 0;
        }

        internal void CallBack(object state)
        {
            compteurMeteo++;
            compteurVehicule++;
            if (compteurVehicule >= 5)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Vitesse: " + vehicule.GetVitesse() + " km/h");

                Console.WriteLine("Altitude: " + vehicule.GetAltitude() + '/' + vehicule.GetAltitudeMax() + " m");

                vehicule.SetDistanceParcourue((int)(vehicule.GetDistanceParcourue() + vehicule.GetVitesse() / 3600 * 5));
                Console.WriteLine("Distance parcourue: " + vehicule.GetDistanceParcourue() + '/' + GetDistanceTotale() + " km");

                Console.WriteLine("Meteo: " + GetMeteo().GetTempsMeteo().ToString());

                vehicule.SetCarburant(vehicule.GetCarburant() - GetConsomationCarburant());
                Console.WriteLine("Carburant restant: " + vehicule.GetCarburant() + '%');

                vehicule.SetDegats(vehicule.GetDegats() + CalculDegats());
                Console.WriteLine("Degats: " + vehicule.GetDegats() + '%');
                //Console.WriteLine("Degats Meteo et Vitesse: " + GetDegats() + '%');

                CheckArrivee();

                CheckAltitudeMax();

                PerteDaltitude();

                CheckCarburant();
                Console.WriteLine("---------------------------------------------");

                compteurVehicule = 0;
            }
            if (compteurMeteo >= 20)
            {
                //meteo.SetTempsMeteo((TempsMeteo)TicMeteo.GetRandom().Next(Enum.GetNames(typeof(TempsMeteo)).Length));
                meteo.SetTempsMeteo((TempsMeteo)random.Next(Enum.GetNames(typeof(TempsMeteo)).Length));
                compteurMeteo = 0;
            }
        }

        internal static void Start()
        {
            timer.Change(0, 1000);
        }

        internal static void Stop()
        {
            timer.Change(Timeout.Infinite, Timeout.Infinite);
        }

        internal Ville GetVilleDepart()
        {
            return villeDepart;
        }

        internal NomVille GetVilleArrive()
        {
            return villeArrivee;
        }

        internal Vehicule GetVehicule()
        {
            return vehicule;
        }

        internal int GetDistanceTotale()
        {
            return villeDepart.GetDistance(GetVilleArrive());
        }

        internal void Quitter()
        {
            Console.WriteLine("Fin du programme");
            Environment.Exit(0);
        }

        internal double GetConsomationCarburant()
        {
            double consomationVitesse = vehicule.GetVitesse() * (1.0 / (Vehicule.MULTIPLICATEUR_VITESSE * 5));  // 1 en vitesse lente, 2 en vitesse croisiere, 3 en vitesse rapide
            double consomationMeteo;
            switch (meteo.GetTempsMeteo())
            {
                case TempsMeteo.SOLEIL:
                    consomationMeteo = 1.0;
                    break;
                case TempsMeteo.VENT:
                    consomationMeteo = 1.2;
                    break;
                case TempsMeteo.PLUIE:
                    consomationMeteo = 1.5;
                    break;
                case TempsMeteo.TEMPETE:
                    consomationMeteo = 2.0;
                    break;
                default:
                    consomationMeteo = 0.0;
                    break;
            }
            return consomationVitesse * consomationMeteo;
        }

        internal double CalculDegats()
        {
            double degatsVitesse = vehicule.GetVitesse() * (1.0 / (Vehicule.MULTIPLICATEUR_VITESSE * 5));  // 1 en vitesse lente, 2 en vitesse croisiere, 3 en vitesse rapide
            double degatsMeteo = 0;
            switch (meteo.GetTempsMeteo())
            {
                case TempsMeteo.SOLEIL:
                    degatsMeteo = 0;
                    break;
                case TempsMeteo.PLUIE:
                    degatsMeteo = 1;
                    break;
                case TempsMeteo.VENT:
                    degatsMeteo = 1.5;
                    break;
                case TempsMeteo.TEMPETE:
                    degatsMeteo = 2;
                    break;
                default:
                    degatsMeteo = 0;
                    break;
            }
            return degatsMeteo + degatsVitesse;
        }

        internal Meteo GetMeteo()
        {
            return meteo;
        }
        private void CheckArrivee()
        {
            if (vehicule.GetDistanceParcourue() >= GetDistanceTotale())
                Console.WriteLine("ATTENTION!!! Vous etes arrives a destination. Veuillez atterrir.");
        }
        private void CheckCarburant()
        {
            if (vehicule.GetCarburant() == 0)
            {
                Console.WriteLine("CRASH!!! Vous n'avez plus de carburant.");
                vehicule.GetHistory().AddMemento(vehicule.CreateMemento("CRASH!!! Vous n'avez plus de carburant."));
                vehicule.Crash();
            }
        }
        private void CheckAltitudeMax()
        {
            if (vehicule.GetAltitude() >= 10000)
            {
                Console.WriteLine("ATTENTION!!! Vous etes a 10000 m d'altitude.");
            }
        }
        private void PerteDaltitude() // TURBULENCE CAUSE METEO
        {
            switch (meteo.GetTempsMeteo())
            {
                case TempsMeteo.VENT:
                    vehicule.SetAltitude(vehicule.GetAltitude() - 50);
                    Console.WriteLine("ATTENTION!!! Turbulences, perte d'altitude.");
                    vehicule.GetHistory().AddMemento(vehicule.CreateMemento("Perte d'altitude -50m."));
                    break;
                case TempsMeteo.TEMPETE:
                    vehicule.SetAltitude(vehicule.GetAltitude() - 100);
                    Console.WriteLine("ATTENTION!!! Turbulences, perte d'altitude.");
                    vehicule.GetHistory().AddMemento(vehicule.CreateMemento("Perte d'altitude -100m."));
                    break;
            }
            if (vehicule.GetAltitude() <= 0)
            {
                Console.WriteLine("CRASH!!! Perte d'altitude.");
                vehicule.Crash();
                vehicule.GetHistory().AddMemento(vehicule.CreateMemento("Crash!!! Perte d'altitude."));
            }
        }
    }
}
