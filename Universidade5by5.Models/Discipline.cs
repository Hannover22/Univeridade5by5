using System;
using System.Collections.Generic;
using System.Text;

namespace Universidade5by5.Models
{
    public class Discipline
    {
        public string Sigla { get; set; }
        public string Nome { get; set; }
        public string Ementa { get; set; }
        public int CargaHoraria { get; set; }

        public Discipline(string sigla, string nome, string ementa, int cargaHoraria)
        {
            Sigla = sigla;
            Nome = nome;
            Ementa = ementa;
            CargaHoraria = cargaHoraria;
        }
    }
}
