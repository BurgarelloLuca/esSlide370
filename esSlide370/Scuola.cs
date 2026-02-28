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

    }
}