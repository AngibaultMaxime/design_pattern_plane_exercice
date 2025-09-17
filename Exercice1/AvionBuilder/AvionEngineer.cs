using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class AvionEngineer
    {
        private IAvionBuilder avionBuilder;
        internal AvionEngineer(IAvionBuilder avionBuilder)
        {
            this.avionBuilder = avionBuilder;
        }
        internal void ConstructAvion(string nom, int autonomie, int altitudeMax, int nbPassagers, int nbMoteurs, string modele)
        {
            avionBuilder.SetNom(nom);
            avionBuilder.SetAutonomie(autonomie);
            avionBuilder.SetAltitudeMax(altitudeMax);
            avionBuilder.SetNbPassagers(nbPassagers);
            avionBuilder.SetNbMoteurs(nbMoteurs);
            avionBuilder.SetModele(modele);
        }
        internal Avion GetAvion()
        {
            return avionBuilder.GetAvion();
        }
    }
}
