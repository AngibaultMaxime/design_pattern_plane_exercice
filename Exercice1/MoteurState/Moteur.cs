using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class Moteur
    {
        private IMoteurState state;
        internal Moteur()
        {
            state = MoteurOff.GetInstance();        // Initialisé à OFF
        }
        internal void SetState(IMoteurState state)
        {
            this.state = state;
        }
        internal IMoteurState GetState() 
        {
            return state;
        }
        internal void SwitchMoteur()
        {
            this.state.SwitchMoteur(this);
        }
    }
}
