using System.ComponentModel.DataAnnotations;

namespace Universidade5by5.Models
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();
        public Student(string name, string cpf)
        {
            this.Name = name;
            this.CPF = cpf;
        }
        
        public Student(int ra, string name, string cpf)
        {
            this.RA = ra;
            this.Name = name;
            this.CPF = cpf;
        }
    }
}
