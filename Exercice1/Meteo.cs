using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Exercice1
{
    internal class Meteo
    {
        private TempsMeteo tempsMeteo;


        internal TempsMeteo GetTempsMeteo()
        {
            return this.tempsMeteo;
        }

        internal void SetTempsMeteo(TempsMeteo tempsMeteo)
        {
            this.tempsMeteo = tempsMeteo;
        }

        /*internal override void OnTic()
        {
            //Console.WriteLine("---------------------------------------------");
            this.tempsMeteo = (TempsMeteo)TicMeteo.GetRandom().Next(Enum.GetNames(typeof(TempsMeteo)).Length);
            //Console.WriteLine("Le temps est " + tempsMeteo.ToString());
            //Console.WriteLine("---------------------------------------------");
        }*/
    }
}
