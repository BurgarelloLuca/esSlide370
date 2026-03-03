using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace esSlide370
{
    public class Scuola
    {
        public List<Insegnante> Insegnanti { get; set; } = new List<Insegnante>();
        public List<Studente> Studenti { get; set; } = new List<Studente>();
        public float mediaVoti(Studente studente)
        {
            if (studente.Voti.Count == 0)
            {
                return 0;
            }
            float somma = 0;
            foreach (var voto in studente.Voti)
            {
                somma += voto.Valore;
            }
            return somma / studente.Voti.Count;
        }
        public List<float> mediaVotiMesePerMese(Studente studente, int anno)
        {
            List<float> medie = new List<float>();
            List<int> conteggio = new List<int>();
            for (int i = 0; i < 12; i++)
            {
                medie.Add(0);
                conteggio.Add(0);
            }
            foreach (var voto in studente.Voti)
            {
                if (voto.Data.Year == anno)
                {
                    int mese = voto.Data.Month - 1;
                    medie[mese] += voto.Valore;
                    conteggio[mese]++;
                }
            }
            for (int i = 0; i < 12; i++)
            {
                if (conteggio[i] > 0)
                    medie[i] /= conteggio[i];
            }
            return medie;
        }

    }
}