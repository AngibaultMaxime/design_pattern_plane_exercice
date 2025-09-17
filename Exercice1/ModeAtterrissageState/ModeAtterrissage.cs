using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class ModeAtterrissage
    {
        private IModeAtterrissageState state;
        internal ModeAtterrissage()
        {
            state = ModeAtterrissageOff.GetInstance();      // Initialisé à OFF
        }
        internal void SetState(IModeAtterrissageState state)
        {
            this.state = state;
        }
        internal IModeAtterrissageState GetState() 
        {
            return state;
        }
        internal void SwitchMode()
        {
            this.state.SwitchMode(this);
        }
    }
}
