using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    internal class History
    {
        private List<Memento> mementos = new List<Memento>();

        internal void AddMemento(Memento memento)
        {
            mementos.Add(memento);
        }
        internal void DisplayAllMementos()
        {
            foreach (var memento in mementos)
            {
                Console.WriteLine($"{memento.GetDate().ToString()}");
                Console.WriteLine($"{memento.GetMessage()}");
                Console.WriteLine($"Vitesse: {memento.GetVitesse()}");
                Console.WriteLine($"Altitude: {memento.GetAltitude()}");
                Console.Write($"Moteur: ");
                if (memento.GetMoteur().GetState() == MoteurOn.GetInstance())
                {
                    Console.Write("On\n");
                }
                else
                {
                    Console.Write("Off\n");
                }
                Console.Write($"Mode Atterrissage: ");
                if (memento.GetModeAtterrissage().GetState() == ModeAtterrissageOn.GetInstance())
                {
                    Console.Write("On\n");
                }
                else
                {
                    Console.Write("Off\n");
                }
                Console.WriteLine($"Carburant: {memento.GetCarburant()}");
                Console.WriteLine($"Degats: {memento.GetDegats()}");
                Console.WriteLine($"Distance Parcourue: {memento.GetDistanceParcourue()}");
                Console.WriteLine();
            }
        }
    }
}
