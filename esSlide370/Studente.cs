using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace esSlide370
{
    public class Studente : Persona
    {
        public Studente(string nome, string cognome, DateTime data) : base(nome, cognome, data)
        {
            Nome = nome;
            Cognome = cognome;
            DataDiNascita = data;
        }
        public List<Voto> Voti { get; set; } = new List<Voto>();
    }
}