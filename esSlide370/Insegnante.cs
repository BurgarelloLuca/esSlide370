using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace esSlide370
{
    public class Insegnante : Persona
    {
        public Insegnante(string nome, string cognome, DateTime data, List<Materia> materie) : base(nome, cognome, data)
        {
            Nome = nome;
            Cognome = cognome;
            DataDiNascita = data;
            Materie = materie;
        }

        public List<Materia> Materie{get;set;} = new List<Materia>();
    }
}