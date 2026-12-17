using Universidade5by5.Models;
using Universidade5by5.Repository;

/*var s = new Student("John Doe", "12345678900");

StudentRepository studentRepository = new StudentRepository();

studentRepository.InsertStudent(s);

s = new Student("Carlos Magno", "1092837465");
var p = new Phone("555-1234", "Pessoal");

studentRepository.SP_CadastrarAluno(s, p);

/// allStudents = studentRepository.GetAllStudents();

//foreach (var item in allStudents)
//{
//Console.WriteLine($"RA: {item.RA}, Nome: {item.Name}, CPF: {item.CPF}");
//}


var phonestudents = studentRepository.GetAllStudentsAndPhone();

foreach (var item in phonestudents)
{
    if(item.Phones.Count > 0)
    {
        Console.WriteLine($"RA: {item.RA}, Nome: {item.Name}, CPF: {item.CPF}");
        Console.WriteLine("Fones:");
        foreach (var phone in item.Phones)
        {
            Console.WriteLine($" Telefone: {phone.Number}, Tipo: {phone.Type}");
        }
    }
    else
    {
        Console.WriteLine($"RA: {item.RA}, Nome: {item.Name}, CPF: {item.CPF} - Sem telefones cadastrados.");
    }
    Console.Write("\n");
}

var updatestudent = new Student(2, "Joaozinho", "89012345689");

studentRepository.UpdateStudent(updatestudent);

studentRepository.DeleteStudent(9);*/

//var discipline = new Discipline("MAT101", "Mathematics", "Basic Mathematics Course", 60);

var disciplineRepository = new DisciplineRepository();

//disciplineRepository.InsertDiscipline(discipline);

//discipline = new Discipline("MAT101", "Mathematics", "Intermediary Mathematics Course", 45);
//disciplineRepository.UpdateDiscipline(discipline);
var AllDisciplines = disciplineRepository.GetAllDisciplines();

foreach(var item in AllDisciplines)
{
    Console.WriteLine($"Sigla: {item.Sigla}, Nome: {item.Nome}, Ementa: {item.Ementa}, Carga Horária: {item.CargaHoraria}");
}

disciplineRepository.DeleteDiscipline("MAT101");
