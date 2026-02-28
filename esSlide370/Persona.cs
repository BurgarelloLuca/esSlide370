using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace esSlide370
{
    public class Persona
    {
        public string Nome
        {
            get => default;
            set
            {
            }
        }

        public string Cognome
        {
            get => default;
            set
            {
            }
        }

        public DateTime DataDiNascita
        {
            get => default;
            set
            {
            }
        }
        public Persona(string nome, string cognome, DateTime data)
        {
            Nome = nome;
            Cognome = cognome;
           DataDiNascita = data;
        }
            public override string ToString()
            {
                return $"{Nome} {Cognome}, nato il {DataDiNascita.ToShortDateString()}";
        }
    }
}