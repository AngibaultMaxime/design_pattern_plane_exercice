using System;
using System.Collections.Generic;
using System.Text;

namespace Exercice1
{
    class Avion : Vehicule
    {
        private int nbPassagers;
        private int nbMoteurs;
        private string modele;

        internal Avion() : base()
        {
            
        }
        internal new void SetAltitudeMax(int altitudeMax)
        {
            base.SetAltitudeMax(altitudeMax);
        }
        internal new void SetAutonomie(int autonomie)
        {
            base.SetAutonomie(autonomie);
        }
        internal void SetModele(string modele)
        {
            this.modele = modele;
        }
        internal void SetNbMoteurs(int nbMoteurs)
        {
            this.nbMoteurs = nbMoteurs;
        }
        internal void SetNbPassagers(int nbPassagers)
        {
            this.nbPassagers = nbPassagers;
        }
        internal new void SetNom(string nom)
        {
            base.SetNom(nom);
        }
    }
}
