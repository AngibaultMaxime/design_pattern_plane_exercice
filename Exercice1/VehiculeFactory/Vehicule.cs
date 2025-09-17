using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;

namespace Exercice1
{
    internal abstract class Vehicule
    {
        internal static int MULTIPLICATEUR_VITESSE = 10000;
        private static int VITESSE_LENTE = 5 * MULTIPLICATEUR_VITESSE;
        private static int VITESSE_CROISIERE = 10 * MULTIPLICATEUR_VITESSE;
        private static int VITESSE_RAPIDE = 15 * MULTIPLICATEUR_VITESSE;
        private static int DECALAGE_VITESSE = 5 * MULTIPLICATEUR_VITESSE;

        private string nom;
        private int vitesse;
        private int autonomie;
        private int altitudeMax;
        private int altitude;
        private Moteur moteur;
        private ModeAtterrissage modeAtterrissage;
        private double carburant;
        private double degats;
        private int distanceParcourue;

        private History history;

        internal void SetNom(string nom)
        {
            this.nom = nom;
        }
        internal void SetAutonomie(int autonomie)
        {
            this.autonomie = autonomie;
        }
        internal void SetAltitudeMax(int altitudeMax)
        {
            this.altitudeMax = altitudeMax;
        }
        internal void Crash()
        {
            Console.WriteLine("Vous etes retourne a la ville de depart.");
            vitesse = 0;
            altitude = 0;
            moteur = new Moteur();
            modeAtterrissage = new ModeAtterrissage();
            carburant = 100;
            degats = 100;  // Les degats seront remis à zéro uniquement si réparation appliquée

            distanceParcourue = 0;
            Vol.Stop();
        }

        internal Vehicule()
        {
            this.nom = "";
            this.vitesse = 0;
            this.autonomie = 0;
            this.altitudeMax = 0;
            this.altitude = 0;
            this.moteur = new Moteur();
            this.modeAtterrissage = new ModeAtterrissage();
            this.carburant = 100;
            this.degats = 0;
            this.distanceParcourue = 0;
            this.history = new History();
        }

        internal int GetDistanceParcourue()
        {
            return distanceParcourue;
        }

        internal double GetCarburant()
        {
            return carburant;
        }

        internal void SetCarburant(double carburant)
        {
            this.carburant = carburant;
        }

        internal void SetDegats(double degats)
        {
            this.degats = degats;
            if (this.degats > 100) this.degats = 100;
        }

        internal double GetDegats()
        {
            return degats;
        }

        internal void SetDistanceParcourue(int distance)
        {
            distanceParcourue = distance;
        }

        internal int GetVitesse()
        {
            return vitesse;
        }
        internal int GetAltitude()
        {
            return altitude;
        }

        internal void SetAltitude(int altitude)
        {
            this.altitude = altitude;
        }

        internal void SwitchMoteur()        
        {
            if (altitude == 0)
            {
                moteur.SwitchMoteur();
                history.AddMemento(CreateMemento("Changement etat moteur"));
            }
            else Console.WriteLine("Vous ne pouvez pas changer l'etat du moteur en altitude.");
        }

        internal void Decoller()
        {
            //if (moteurIsOn)
            if (moteur.GetState() == MoteurOn.GetInstance())
            {
                if (degats < 100)
                {
                    Console.WriteLine("Decollage");
                    vitesse = VITESSE_LENTE;
                    altitude += 1000;
                    history.AddMemento(CreateMemento("Decollage"));
                    Vol.Start();
                }
                else Console.WriteLine("Decollage annule: les degats sont a 100%.");
            }
            else Console.WriteLine("Decollage annule: les moteurs ne sont pas allumes.");
        }

        internal void AugmenterAltitude()
        {
            // if (moteurIsOn && altitude != 0)
            if (moteur.GetState() == MoteurOn.GetInstance() && altitude != 0)
            {
                altitude += 1000;
                history.AddMemento(CreateMemento("Augmentation Altitude"));
                Console.WriteLine("Altitude augmentee de 1000m");
                Console.WriteLine("Altitude actuelle: " + altitude + '/' + altitudeMax);
                if (altitude > altitudeMax || altitude >= 12000)
                {
                    Console.WriteLine("CRASH!!! Altitude maximale depassee.");
                    history.AddMemento(CreateMemento("CRASH !!! Altitude maximale depassee."));
                    Crash();
                }
            } else Console.WriteLine("Decollage non effectue. Veuillez allumer les moteurs et decoller avant d'augmenter l'altitude.");
        }

        internal void DiminuerAltitude()
        {
            if (altitude > 1000)
            {
                altitude -= 1000;
                Console.WriteLine("Altitude reduite de 1000m");
                Console.WriteLine("Altitude actuelle: " + altitude);
                history.AddMemento(CreateMemento("Diminution de l'altitude"));
            }
            else if (altitude <= 1000 && modeAtterrissage.GetState() == ModeAtterrissageOn.GetInstance())
            {
                altitude = 0;
                vitesse = 0;
                Console.WriteLine("Aterrisage effectue.");

                history.AddMemento(CreateMemento("Aterrissage"));
                Vol.Stop();
            }
            else if (vitesse == 0) Console.WriteLine("Diminution d'altitude impossible. Vous n'avez pas decolle.");
            else
            {
                Console.WriteLine("CRASH!!! Vous avez atterri sans le mode aterrissage.");
                history.AddMemento(CreateMemento("CRASH !!! Vous avez aterri sans le mode atterrissage."));
                Crash();
            }
        }

        internal void AugmenterVitesse()
        {
            if (moteur.GetState() == MoteurOn.GetInstance())
            {
                if (altitude > 0)
                {
                    if (vitesse < VITESSE_RAPIDE)
                    {
                        vitesse += DECALAGE_VITESSE;
                        Console.WriteLine("Vitesse augmentee.");
                        Console.WriteLine("Vitesse actuelle: " + vitesse);
                        history.AddMemento(CreateMemento("Augmentation de la vitesse."));
                    }
                    else Console.WriteLine("Vitesse maximale deja atteinte.");
                }
                else Console.WriteLine("Augmentation de vitesse impossible. Veuillez decoller");
            }
            else Console.WriteLine("Augmentation de vitesse impossible. Veuillez allumer les moteurs.");
        }

        internal void DiminuerVitesse()
        {
            if (moteur.GetState() == MoteurOn.GetInstance())
            {
                if (vitesse > VITESSE_LENTE)
                {
                    vitesse -= DECALAGE_VITESSE;
                    Console.WriteLine("Vitesse diminuee.");
                    Console.WriteLine("Vitesse actuelle: " + vitesse);
                    history.AddMemento(CreateMemento("Diminution de la vitesse."));
                }
                else Console.WriteLine("Vitesse minimale deja atteinte.");
            }
            else Console.WriteLine("Diminution de vitesse impossible. Vehicule a l'arret.");
        }

        internal void SwitchModeAterrissage()
        {
            modeAtterrissage.SwitchMode();
            history.AddMemento(CreateMemento("Changement du mode atterrissage."));
        }

        internal void AfficherEtat(Vol vol) 
        {
            Console.WriteLine("Etat du vehicule:");
            Console.WriteLine("Nom: " + nom);
            Console.WriteLine("Vitesse: " + vitesse);
            Console.WriteLine("Autonomie: " + autonomie);
            Console.WriteLine("Altitude maximale: " + altitudeMax);
            Console.WriteLine("Altitude actuelle: " + altitude);
            
            Console.Write("Etat moteur: ");
            if (moteur.GetState() == MoteurOn.GetInstance()) Console.Write("ON\n");
            else Console.Write("OFF\n");

            Console.Write("Mode atterrissage: ");
            if (modeAtterrissage.GetState() == ModeAtterrissageOn.GetInstance()) Console.Write("ON\n");
            else Console.Write("OFF\n");

            Console.WriteLine("Carburant restant: " + carburant);
            Console.WriteLine("Degats: " + degats + "%");
            Console.WriteLine("Distance restante: " + (vol.GetDistanceTotale() - distanceParcourue) + "km");
            Console.WriteLine("Meteo: " + vol.GetMeteo().GetTempsMeteo().ToString());
        }
        internal void Reparer()
        {
            if (moteur.GetState() == MoteurOff.GetInstance() && altitude == 0)
            {
                if (degats > 0)
                {
                    Console.WriteLine("Reparation effectuee.");
                    degats = 0;
                    history.AddMemento(CreateMemento("Reparation du vehicule."));
                } else Console.WriteLine("Aucun degat a reparer.");
            }
            else Console.WriteLine("Reparation impossible. Veuillez etre au sol avec le moteur eteint.");
        }

        internal void Ravitailler()
        {
            if (moteur.GetState() == MoteurOff.GetInstance() && altitude == 0)
            {
                carburant = 100;
                Console.WriteLine("Ravitaillement effectue.");
                history.AddMemento(CreateMemento("Ravitaillement du vehicule."));
            }
            else Console.WriteLine("Ravitaillement impossible. Veuillez etre au sol et avoir le moteur eteint.");
        }
        internal int GetAltitudeMax()
        {
            return altitudeMax;
        }
        
        internal History GetHistory()
        {
            return history;
        }

        internal Memento CreateMemento(string message) 
        {
            return new Memento(vitesse, altitude, moteur, modeAtterrissage, carburant, degats, distanceParcourue, message);
        }

        internal Moteur GetMoteur()
        {
            return moteur;
        }
        internal ModeAtterrissage GetModeAtterrissage()
        {
            return modeAtterrissage;
        }

        internal void DecollageAuto()
        {
            if (moteur.GetState() == MoteurOff.GetInstance()) SwitchMoteur();
            Decoller();
            while (modeAtterrissage.GetState() == ModeAtterrissageOff.GetInstance() && (Math.Min(12000, altitudeMax) - 1000) >= altitude) AugmenterAltitude();
            while (vitesse < VITESSE_RAPIDE) AugmenterVitesse();
        }

        internal void AtterrissageAuto()
        {
            if (modeAtterrissage.GetState() == ModeAtterrissageOff.GetInstance()) SwitchModeAterrissage();
            while (vitesse > VITESSE_LENTE) DiminuerVitesse();
            while (altitude > 0) DiminuerAltitude();
            if (moteur.GetState() == MoteurOn.GetInstance()) SwitchMoteur();
        }
    }
}
