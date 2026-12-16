using Universidade5by5.Models;
using Universidade5by5.Repository;

var s = new Student("John Doe", "12345678900");

StudentRepository studentRepository = new StudentRepository();

studentRepository.InsertStudent(s);

s = new Student("Jane Smith", "98765432100");

studentRepository.SP_CadastrarAluno(s);


