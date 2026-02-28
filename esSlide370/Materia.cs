using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace esSlide370
{
    public class Materia
    {
        public Materia() { }
        public Materia(int id, string descrizione)
        {
            Id =id;
            Descrizione = descrizione;
        }

        public int Id
        {
            get => default;
            set
            {
            }
        }

        public string Descrizione
        {
            get => default;
            set
            {
            }
        }
        public override string ToString()
        {
             return Descrizione;
        }
    }
}