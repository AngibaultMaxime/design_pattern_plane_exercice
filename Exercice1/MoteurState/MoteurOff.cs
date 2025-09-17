using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class MoteurOff : IMoteurState
    {
        private static readonly IMoteurState instance = new MoteurOff();
        private MoteurOff() { }
        public void SwitchMoteur(Moteur moteur)
        {
            moteur.SetState(MoteurOn.GetInstance());
            Console.WriteLine("Les moteurs sont allumes.");
        }
        internal static IMoteurState GetInstance()
        {
            return instance;
        }
    }
}
