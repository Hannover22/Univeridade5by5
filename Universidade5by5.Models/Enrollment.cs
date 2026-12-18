using System;
using System.Collections.Generic;
using System.Text;

namespace Universidade5by5.Models
{
    public class Enrollment
    {
        public int Codigo { get; set; }
        public int  Aluno { get; set; }
        public int Ano { get; set; }
        public int Semestre { get; set; }
        public char Situacao { get; set; }

        public Enrollment (int codigo, int aluno, int ano, int semestre, char situacao)
        {
            this.Codigo = codigo;
            this.Aluno = aluno;
            this.Ano = ano;
            this.Semestre = semestre;
            this.Situacao = situacao;
        }

        public Enrollment(int aluno, int ano, int semestre, char situacao)
        {
            this.Aluno = aluno;
            this.Ano = ano;
            this.Semestre = semestre;
            this.Situacao = situacao;
        }
    }
}
