using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal interface IAvionBuilder
    {
        void SetAltitudeMax(int altitudeMax);
        void SetAutonomie(int autonomie);
        void SetModele(string modele);
        void SetNbMoteurs(int nbMoteurs);
        void SetNbPassagers(int nbPassagers);
        void SetNom(string nom);
        Avion GetAvion();
    }
}
