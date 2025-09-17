using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class Memento
    {
        private DateTime date;
        private int vitesse;
        private int altitude;
        private Moteur moteur;
        private ModeAtterrissage modeAtterrissage;
        private double carburant;
        private double degats;
        private int distanceParcourue;
        private string message;

        internal Memento(int vitesse, int altitude, Moteur moteur, ModeAtterrissage modeAtterrissage, double carburant, double degats, int distanceParcourue, string message) 
        {
            date = DateTime.Now;
            this.vitesse = vitesse;
            this.altitude = altitude;
            this.moteur = moteur;
            this.modeAtterrissage = modeAtterrissage;
            this.carburant = carburant;
            this.degats = degats;
            this.distanceParcourue = distanceParcourue;
            this.message = message;
        }
        internal DateTime GetDate()
        {
            return date;
        }
        internal int GetVitesse()
        {
            return vitesse;
        }
        internal int GetAltitude()
        {
            return altitude;
        }
        internal Moteur GetMoteur()
        {
            return moteur;
        }
        internal ModeAtterrissage GetModeAtterrissage()
        {
            return modeAtterrissage;
        }
        internal double GetCarburant()
        {
            return carburant;
        }   
        internal double GetDegats()
        {
            return degats;
        }
        internal int GetDistanceParcourue()
        {
            return distanceParcourue;
        }
        internal string GetMessage()
        {
            return message;
        }
    }
}
