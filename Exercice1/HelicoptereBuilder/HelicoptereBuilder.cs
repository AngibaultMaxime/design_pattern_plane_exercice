using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class HelicoptereBuilder : IHelicoptereBuilder
    {
        private Helicoptere helicoptere;
        public HelicoptereBuilder()
        {
            helicoptere = new Helicoptere();
        }
        public void SetAltitudeMax(int altitudeMax)
        {
            helicoptere.SetAltitudeMax(altitudeMax);
        }
        public void SetAutonomie(int autonomie)
        {
            helicoptere.SetAutonomie(autonomie);
        }
        public void SetNbRotors(int nbRotors)
        {
            helicoptere.SetNbRotors(nbRotors);
        }
        public void SetCapaciteVolStationnaire(bool capaciteVolStationnaire)
        {
            helicoptere.SetCapaciteVolStationnaire(capaciteVolStationnaire);
        }
        public void SetType(string type)
        {
            helicoptere.SetType(type);
        }
        public void SetNom(string nom)
        {
            helicoptere.SetNom(nom);
        }
        public Helicoptere GetHelicoptere()
        {
            return helicoptere;
        }
    }
}
