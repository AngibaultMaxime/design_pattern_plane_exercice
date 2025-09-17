using System;
using System.Collections.Generic;
using System.Text;

namespace Exercice1
{
    class Ville
    {
        private NomVille nom;
        Dictionary<NomVille, Dictionary<NomVille, int>> distances;

        internal Ville(NomVille nom)
        {
            this.nom = nom;
            distances = new Dictionary<NomVille, Dictionary<NomVille, int>>();
            distances[NomVille.ALGER] = new Dictionary<NomVille, int>()
            {
                {NomVille.BARCELONE, 520},
                {NomVille.MONTREAL, 6000},
                {NomVille.PARIS, 1300},
                {NomVille.TOKYO, 10500}
            };
            distances[NomVille.BARCELONE] = new Dictionary<NomVille, int>()
            {
                {NomVille.ALGER, 520},
                {NomVille.MONTREAL, 6000},
                {NomVille.PARIS, 830},
                {NomVille.TOKYO, 10400}
            };
            distances[NomVille.MONTREAL] = new Dictionary<NomVille, int>()
            {
                {NomVille.ALGER, 6000},
                {NomVille.BARCELONE, 6000},
                {NomVille.PARIS, 5500},
                {NomVille.TOKYO, 10000}
            };
            distances[NomVille.PARIS] = new Dictionary<NomVille, int>()
            {
                {NomVille.ALGER, 1300},
                {NomVille.BARCELONE, 830},
                {NomVille.MONTREAL, 5500},
                {NomVille.TOKYO, 9700}
            };
            distances[NomVille.TOKYO] = new Dictionary<NomVille, int>()
            {
                {NomVille.ALGER, 10500},
                {NomVille.BARCELONE, 10400},
                {NomVille.PARIS, 9700},
                {NomVille.MONTREAL, 10000}
            };
        }

        internal string GetNom()
        {
            return nom.ToString();
        }
        internal int GetDistance(NomVille arrivee)
        {
            return distances[this.nom][arrivee];
        }
    }
}
