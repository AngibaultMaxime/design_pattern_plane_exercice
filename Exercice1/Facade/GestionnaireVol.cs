using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice1
{
    class GestionnaireVol
    {
        private Vol vol;

        internal GestionnaireVol(Vol vol)
        {
            this.vol = vol;
        }
        internal Vol GetVol()
        {
            return vol;
        }
        internal async Task PiloteAutomatiqueAsync()
        {
            Vehicule vehicule = vol.GetVehicule();

            if (vehicule.GetAltitude() == 0) vehicule.DecollageAuto();
            if (vehicule.GetCarburant() < 5)
            {
                vehicule.AtterrissageAuto();
                vehicule.Ravitailler();
                vehicule.DecollageAuto();
            }
            if (vehicule.GetDegats() > 90)
            {
                vehicule.AtterrissageAuto();
                vehicule.Reparer();
                vehicule.DecollageAuto();
            }
            await Task.Delay(5000);
            while (vehicule.GetDistanceParcourue() < vol.GetDistanceTotale()) await PiloteAutomatiqueAsync();
            vehicule.AtterrissageAuto();
            Console.WriteLine("Vous etes arrives a destination, bravo!!! Veuillez descendre du vehicule.");
        }
        internal void SwitchMoteur()
        {
            vol.GetVehicule().SwitchMoteur();
        }
        internal void Decoller()
        {
            vol.GetVehicule().Decoller();
        }
        internal void AugmenterAltitude()
        {
            vol.GetVehicule().AugmenterAltitude();
        }
        internal void DiminuerAltitude()
        {
            vol.GetVehicule().DiminuerAltitude();
        }
        internal void AugmenterVitesse()
        {
            vol.GetVehicule().AugmenterVitesse();
        }
        internal void DiminuerVitesse()
        {
            vol.GetVehicule().DiminuerVitesse();
        }
        internal void SwitchModeAtterrissage()
        {
            vol.GetVehicule().SwitchModeAterrissage();
        }
        internal void Ravitailler()
        {
            vol.GetVehicule().Ravitailler();
        }
        internal void Reparer()
        {
            vol.GetVehicule().Reparer();
        }
        internal void AfficherEtat()
        {
            vol.GetVehicule().AfficherEtat(vol);
        }
        internal void DisplayAllMementos()
        {
            vol.GetVehicule().GetHistory().DisplayAllMementos();
        }
        internal void Quitter()
        {
            vol.Quitter();
        }
    }
}
