using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class ModeAtterrissageOn : IModeAtterrissageState
    {
        private static readonly IModeAtterrissageState instance = new ModeAtterrissageOn();
        private ModeAtterrissageOn() { }
        public void SwitchMode(ModeAtterrissage modeAtterrissage)
        {
            modeAtterrissage.SetState(ModeAtterrissageOff.GetInstance());
            Console.WriteLine("Mode atterissage desactive.");
        }
        internal static IModeAtterrissageState GetInstance()
        {
            return instance;
        }
    }
}
