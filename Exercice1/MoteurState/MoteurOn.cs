using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class MoteurOn : IMoteurState
    {
        private static readonly IMoteurState instance = new MoteurOn();
        private MoteurOn() { }
        public void SwitchMoteur(Moteur moteur)
        {
            moteur.SetState(MoteurOff.GetInstance());
            Console.WriteLine("Les moteurs sont eteints");
        }
        internal static IMoteurState GetInstance()
        {
            return instance;
        }
    }
}
