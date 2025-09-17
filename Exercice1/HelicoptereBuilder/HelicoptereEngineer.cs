using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class HelicoptereEngineer
    {
        private IHelicoptereBuilder helicoptereBuilder;
        public HelicoptereEngineer(IHelicoptereBuilder helicoptereBuilder)
        {
            this.helicoptereBuilder = helicoptereBuilder;
        }
        public void ConstructHelicoptere(string nom, int autonomie, int altitudeMax, int nbRotors, bool capaciteVolStationnaire, string type)
        {
            helicoptereBuilder.SetNom(nom);
            helicoptereBuilder.SetAutonomie(autonomie);
            helicoptereBuilder.SetAltitudeMax(altitudeMax);
            helicoptereBuilder.SetNbRotors(nbRotors);
            helicoptereBuilder.SetCapaciteVolStationnaire(capaciteVolStationnaire);
            helicoptereBuilder.SetType(type);
        }
        public Helicoptere GetHelicoptere()
        {
            return (Helicoptere)helicoptereBuilder.GetHelicoptere();
        }
    }
}
