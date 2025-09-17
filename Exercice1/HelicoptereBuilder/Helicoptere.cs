using System;
using System.Collections.Generic;
using System.Text;

namespace Exercice1
{
    class Helicoptere : Vehicule
    {
        private int nbRotors;
        private bool capaciteVolStationnaire;
        private string type;
        internal Helicoptere() : base()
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
        internal void SetCapaciteVolStationnaire(bool capaciteVolStationnaire)
        {
            this.capaciteVolStationnaire = capaciteVolStationnaire;
        }
        internal void SetNbRotors(int nbRotors)
        {
            this.nbRotors = nbRotors;
        }
        internal new void SetNom(string nom)
        {
            base.SetNom(nom);
        }
        internal void SetType(string type)
        {
            this.type = type;
        }
    }
}
