using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class VehiculeFactory
    {
        internal static Vehicule GetVehicule(string nom, int autonomie, int altitudeMax, int nbPassagers, int nbMoteurs, string modele)
        {
            AvionEngineer avionEngineer = new AvionEngineer(new AvionBuilder());
            avionEngineer.ConstructAvion(nom, autonomie, altitudeMax, nbPassagers, nbMoteurs, modele);
            
            return avionEngineer.GetAvion();
        }
        
        internal static Vehicule GetVehicule(string nom, int autonomie, int altitudeMax, int nbRotors, bool capaciteVolStationnaire, string type)
        {
            HelicoptereEngineer helicoptereEngineer = new HelicoptereEngineer(new HelicoptereBuilder());
            helicoptereEngineer.ConstructHelicoptere(nom, autonomie, altitudeMax, nbRotors, capaciteVolStationnaire, type);

            return helicoptereEngineer.GetHelicoptere();
        }
    }
}
