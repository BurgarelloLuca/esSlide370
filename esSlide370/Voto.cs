using System;

namespace esSlide370
{
    public class Voto
    {
        public Voto(DateTime data, Materia materia, int voto)
        {
            Data = data;
            Materia = materia;
            Valore = voto;
        }

        public DateTime Data { get; set; } = new DateTime();

        public Materia Materia { get; set; } = new Materia();

        public int Valore { get; set; }

        public override string ToString()
        {
            return $"{Data.ToShortDateString()} - {Materia?.Descrizione} - {Valore}";
        }
    }
}