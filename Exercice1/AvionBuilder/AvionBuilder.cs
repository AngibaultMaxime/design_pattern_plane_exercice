using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class AvionBuilder: IAvionBuilder
    {
        private Avion avion;
        public AvionBuilder()
        {
            avion = new Avion();
        }
        public void SetAltitudeMax(int altitudeMax)
        {
            avion.SetAltitudeMax(altitudeMax);
        }
        public void SetAutonomie(int autonomie)
        {
            avion.SetAutonomie(autonomie);
        }
        public void SetModele(string modele)
        {
            avion.SetModele(modele);
        }
        public void SetNbMoteurs(int nbMoteurs)
        {
            avion.SetNbMoteurs(nbMoteurs);
        }
        public void SetNbPassagers(int nbPassagers)
        {
            avion.SetNbPassagers(nbPassagers);
        }
        public void SetNom(string nom)
        {
            avion.SetNom(nom);
        }
        public Avion GetAvion()
        {
            return avion;
        }
    }
}
