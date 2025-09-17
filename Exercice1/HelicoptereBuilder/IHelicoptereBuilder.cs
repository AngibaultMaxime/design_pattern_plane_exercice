using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal interface IHelicoptereBuilder
    {
        void SetAltitudeMax(int altitudeMax);
        void SetAutonomie(int autonomie);
        void SetNbRotors(int nbRotors);
        void SetCapaciteVolStationnaire(bool capaciteVolStationnaire);
        void SetType(string type);
        void SetNom(string nom);
        Helicoptere GetHelicoptere();
    }
}
