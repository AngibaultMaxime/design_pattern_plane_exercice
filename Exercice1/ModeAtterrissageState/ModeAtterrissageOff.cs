using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class ModeAtterrissageOff : IModeAtterrissageState
    {
        private static readonly IModeAtterrissageState instance = new ModeAtterrissageOff();
        private ModeAtterrissageOff() { }
        public void SwitchMode(ModeAtterrissage modeAtterrissage)
        {
            modeAtterrissage.SetState(ModeAtterrissageOn.GetInstance());
            Console.WriteLine("Mode atterissage active.");
        }
        internal static IModeAtterrissageState GetInstance()
        {
            return instance;
        }
    }
}
