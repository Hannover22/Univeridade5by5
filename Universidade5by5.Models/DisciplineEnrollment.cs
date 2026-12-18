using System;
using System.Collections.Generic;
using System.Text;

namespace Universidade5by5.Models
{
    public class DisciplineEnrollment
    {
        public int ID { get; set; }
        public int SUB { get; set; }
        public decimal Nota1 { get; set; }
        public decimal Nota2 { get; set; }
        public int Faltas { get; set; }
        public string Situacao { get; set; }
        public decimal MediaFinal { get; set; }
        public string Sigla_Disciplina { get; set; }
        public int Matricula { get; set; }
        public int Ano { get; set; }
        public int Semestre { get; set; }

        public DisciplineEnrollment(int id, int sub, decimal nota1, decimal nota2, int faltas, string situacao, decimal mediaFinal, string sigla_Disciplina, int matricula, int ano, int semestre)
        {
            ID = id;
            SUB = sub;
            Nota1 = nota1;
            Nota2 = nota2;
            Faltas = faltas;
            Situacao = situacao;
            MediaFinal = mediaFinal;
            Sigla_Disciplina = sigla_Disciplina;
            Matricula = matricula;
            Ano = ano;
            Semestre = semestre;
        }

        public DisciplineEnrollment(int sub, decimal nota1, decimal nota2, int faltas, string situacao, decimal mediaFinal, string sigla_Disciplina, int matricula, int ano, int semestre)
        {
            SUB = sub;
            Nota1 = nota1;
            Nota2 = nota2;
            Faltas = faltas;
            Situacao = situacao;
            MediaFinal = mediaFinal;
            Sigla_Disciplina = sigla_Disciplina;
            Matricula = matricula;
            Ano = ano;
            Semestre = semestre;
        }

        public DisciplineEnrollment(int faltas, string situacao, string sigla_Disciplina, int matricula, int ano, int semestre)
        {
            Faltas = faltas;
            Situacao = situacao;
            Sigla_Disciplina = sigla_Disciplina;
            Matricula = matricula;
            Ano = ano;
            Semestre = semestre;
        }

        public DisciplineEnrollment(string sigla_Disciplina, int matricula, int ano, int semestre)
        {
            Sigla_Disciplina = sigla_Disciplina;
            Matricula = matricula;
            Ano = ano;
            Semestre = semestre;
        }
    }
}
