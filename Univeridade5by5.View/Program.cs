
using Universidade5by5.Models;
using Universidade5by5.Repository;

DisciplineRepository disciplineRepository = new DisciplineRepository();
StudentRepository studentRepository = new StudentRepository();
EnrollmentRepository enrollmentRepository = new EnrollmentRepository();
DERepository dERepository = new DERepository();

int option;

do
{
    Console.Clear();

    Console.WriteLine("==================================");
    Console.WriteLine("       SISTEMA ACADÊMICO");
    Console.WriteLine("==================================");
    Console.WriteLine("1 - Gerenciar Alunos");
    Console.WriteLine("2 - Gerenciar Disciplinas");
    Console.WriteLine("3 - Gerenciar Matrículas");
    Console.WriteLine("4 - Gerenciar Disciplina-Matrícula");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("==================================");
    Console.Write("Escolha uma opção: ");

    int.TryParse(Console.ReadLine(), out option);

    switch (option)
    {
        case 1:
            MenuAlunos(studentRepository);
            break;

        case 2:
            MenuDisciplinas(disciplineRepository);
            break;

        case 3:
            MenuMatriculas(enrollmentRepository);
            break;

        case 4:
             MenuDE(dERepository);
            break;  

        case 0:
            Console.WriteLine("Encerrando o sistema...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            Pausar();
            break;
    }

} while (option != 0);


void MenuAlunos(StudentRepository repository)
{
    int option;

    do
    {
        Console.Clear();

        Console.WriteLine("========= GERENCIAR ALUNOS =========");
        Console.WriteLine("1 - Cadastrar aluno");
        Console.WriteLine("2 - Cadastrar aluno com telefone");
        Console.WriteLine("3 - Listar todos os alunos");
        Console.WriteLine("4 - Listar alunos e telefones");
        Console.WriteLine("5 - Atualizar aluno");
        Console.WriteLine("6 - Excluir aluno");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha: ");

        int.TryParse(Console.ReadLine(), out option);

        switch (option)
        {
            case 1:
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("CPF: ");
                string cpf = Console.ReadLine();

                Student student = new Student(nome, cpf);

                repository.InsertStudent(student);

                Console.WriteLine("Aluno cadastrado!");
                Pausar();
                break;

            case 2:
                Console.Write("Nome: ");
                nome = Console.ReadLine();

                Console.Write("CPF: ");
                cpf = Console.ReadLine();

                Console.Write("Telefone: ");
                string numero = Console.ReadLine();

                Console.Write("Tipo do telefone: ");
                string tipo = Console.ReadLine();

                student = new Student(nome, cpf);
                Phone phone = new Phone(numero, tipo);

                repository.SP_CadastrarAluno(student, phone);

                Console.WriteLine("Aluno e telefone cadastrados!");
                Pausar();
                break;

            case 3:
                var allStudents = repository.GetAllStudents();

                foreach (var item in allStudents)
                {
                    Console.WriteLine($"RA: {item.RA}, Nome: {item.Name}, CPF: {item.CPF}");
                }

                Pausar();
                break;

            case 4:
                var phoneStudents = repository.GetAllStudentsAndPhone();

                foreach (var item in phoneStudents)
                {
                    Console.WriteLine(
                        $"RA: {item.RA}, Nome: {item.Name}, CPF: {item.CPF}");

                    if (item.Phones.Count > 0)
                    {
                        Console.WriteLine("Telefones:");

                        foreach (var phoneItem in item.Phones)
                        {
                            Console.WriteLine($"Telefone: {phoneItem.Number}, Tipo: {phoneItem.Type}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Sem telefones cadastrados.");
                    }

                    Console.WriteLine();
                }

                Pausar();
                break;

            case 5:
                Console.Write("RA do aluno: ");
                int ra = int.Parse(Console.ReadLine());

                Console.Write("Novo nome: ");
                nome = Console.ReadLine();

                Console.Write("Novo CPF: ");
                cpf = Console.ReadLine();

                student = new Student(ra, nome, cpf);

                repository.UpdateStudent(student);

                Console.WriteLine("Aluno atualizado!");
                Pausar();
                break;

            case 6:
                Console.Write("RA do aluno que deseja excluir: ");
                ra = int.Parse(Console.ReadLine());

                repository.DeleteStudent(ra);

                Console.WriteLine("Aluno excluído!");
                Pausar();
                break;
        }

    } while (option != 0);
}


void MenuDisciplinas(DisciplineRepository repository)
{
    int option;

    do
    {
        Console.Clear();

        Console.WriteLine("======= GERENCIAR DISCIPLINAS =======");
        Console.WriteLine("1 - Cadastrar disciplina");
        Console.WriteLine("2 - Listar disciplinas");
        Console.WriteLine("3 - Atualizar disciplina");
        Console.WriteLine("4 - Excluir disciplina");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha: ");

        int.TryParse(Console.ReadLine(), out option);

        switch (option)
        {
            case 1:
                Console.Write("Sigla: ");
                string sigla = Console.ReadLine();

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Ementa: ");
                string ementa = Console.ReadLine();

                Console.Write("Carga horária: ");
                int carga = int.Parse(Console.ReadLine());

                Discipline discipline = new Discipline(
                    sigla, nome, ementa, carga);

                repository.InsertDiscipline(discipline);

                Console.WriteLine("Disciplina cadastrada!");
                Pausar();
                break;

            case 2:
                var allDisciplines = repository.GetAllDisciplines();

                foreach (var item in allDisciplines)
                {
                    Console.WriteLine(
                        $"Sigla: {item.Sigla}, Nome: {item.Nome}, " +
                        $"Ementa: {item.Ementa}, Carga Horária: {item.CargaHoraria}");
                }

                Pausar();
                break;

            case 3:
                Console.Write("Sigla: ");
                sigla = Console.ReadLine();

                Console.Write("Novo nome: ");
                nome = Console.ReadLine();

                Console.Write("Nova ementa: ");
                ementa = Console.ReadLine();

                Console.Write("Nova carga horária: ");
                carga = int.Parse(Console.ReadLine());

                discipline = new Discipline(
                    sigla, nome, ementa, carga);

                repository.UpdateDiscipline(discipline);

                Console.WriteLine("Disciplina atualizada!");
                Pausar();
                break;

            case 4:
                Console.Write("Sigla da disciplina: ");
                sigla = Console.ReadLine();

                repository.DeleteDiscipline(sigla);

                Console.WriteLine("Disciplina excluída!");
                Pausar();
                break;
        }

    } while (option != 0);
}


void MenuMatriculas(EnrollmentRepository repository)
{
    int option;

    do
    {
        Console.Clear();

        Console.WriteLine("======= GERENCIAR MATRÍCULAS =======");
        Console.WriteLine("1 - Cadastrar matrícula");
        Console.WriteLine("2 - Listar matrículas");
        Console.WriteLine("3 - Atualizar matrícula");
        Console.WriteLine("4 - Inativar matrícula");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha: ");

        int.TryParse(Console.ReadLine(), out option);

        switch (option)
        {
            case 1:
                Console.Write("RA do aluno: ");
                int aluno = int.Parse(Console.ReadLine());

                Console.Write("Ano: ");
                int ano = int.Parse(Console.ReadLine());

                Console.Write("Semestre: ");
                int semestre = int.Parse(Console.ReadLine());

                Console.Write("Situação: ");
                char situacao = char.Parse(Console.ReadLine());

                Enrollment enrollment = new Enrollment(
                    aluno, ano, semestre, situacao);

                repository.InsertMatricula(enrollment);

                Console.WriteLine("Matrícula cadastrada!");
                Pausar();
                break;

            case 2:
                List<Enrollment> allEnrollments =
                    repository.GetAllMatriculas();

                foreach (Enrollment item in allEnrollments)
                {
                    Console.WriteLine(
                        $"Código: {item.Codigo}, Aluno: {item.Aluno}, " +
                        $"Ano: {item.Ano}, Semestre: {item.Semestre}, " +
                        $"Situação: {item.Situacao}");
                }

                Pausar();
                break;

            case 3:
                Console.Write("Código da matrícula: ");
                int codigo = int.Parse(Console.ReadLine());

                Console.Write("RA do aluno: ");
                aluno = int.Parse(Console.ReadLine());

                Console.Write("Ano: ");
                ano = int.Parse(Console.ReadLine());

                Console.Write("Semestre: ");
                semestre = int.Parse(Console.ReadLine());

                Console.Write("Situação: ");
                situacao = char.Parse(Console.ReadLine());

                enrollment = new Enrollment(
                    codigo, aluno, ano, semestre, situacao);

                repository.UpdateMatricula(enrollment);

                Console.WriteLine("Matrícula atualizada!");
                Pausar();
                break;

            case 4:
                Console.Write("Código da matrícula: ");
                codigo = int.Parse(Console.ReadLine());

                repository.InativeMatricula(codigo);

                Console.WriteLine("Matrícula inativada!");
                Pausar();
                break;
        }

    } while (option != 0);
}


void MenuDE(DERepository repository)
{
    int option;

    do
    {
        Console.Clear();

        Console.WriteLine("===== DISCIPLINAS E MATRÍCULAS =====");
        Console.WriteLine("1 - Cadastrar registro completo");
        Console.WriteLine("2 - Cadastrar registro básico");
        Console.WriteLine("3 - Atualizar registro");
        Console.WriteLine("4 - Listar registros");
        Console.WriteLine("5 - Excluir registro");
        Console.WriteLine("6 - Registrar Nota 1");
        Console.WriteLine("7 - Registrar Nota 2");
        Console.WriteLine("8 - Registrar faltas");
        Console.WriteLine("9 - Atualizar situação");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha: ");

        int.TryParse(Console.ReadLine(), out option);

        switch (option)
        {
            case 1:
                {

                    Console.Write("Faltas: ");
                    int faltas = int.Parse(Console.ReadLine());

                    Console.Write("Situação: ");
                    string situacao = Console.ReadLine();

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    DisciplineEnrollment de = new DisciplineEnrollment(faltas, situacao, sigla, matricula, ano, semestre);

                    bool result = repository.InsertDE(de);

                    if (result)
                    {
                        Console.WriteLine("Registro cadastrado");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao cadastrar registro");
                    }

                    Pausar();
                    break;
                }

            case 2:
                {

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    DisciplineEnrollment de = new DisciplineEnrollment(sigla, matricula, ano, semestre);

                    bool result = repository.InsertBasicDE(de);

                    if (result)
                    {
                        Console.WriteLine("Registro basico cadastrado");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao cadastrar registro");
                    }

                    Pausar();
                    break;
                }

            case 3:
                {

                    Console.Write("SUB: ");
                    int sub = int.Parse(Console.ReadLine());

                    Console.Write("Nota 1: ");
                    decimal nota1 = decimal.Parse(Console.ReadLine());

                    Console.Write("Nota 2: ");
                    decimal nota2 = decimal.Parse(Console.ReadLine());

                    Console.Write("Faltas: ");
                    int faltas = int.Parse(Console.ReadLine());

                    Console.Write("Situação: ");
                    string situacao = Console.ReadLine();

                    Console.Write("Média final: ");
                    decimal media = decimal.Parse(Console.ReadLine());

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    DisciplineEnrollment de = new DisciplineEnrollment(sub, nota1, nota2, faltas, situacao, media, sigla, matricula, ano, semestre);

                    bool result = repository.UpdateDE(de);

                    if (result)
                    {
                        Console.WriteLine("Registro atualizado");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao atualizar registro");
                    }

                    Pausar();
                    break;
                }

            case 4:
                {
                    List<DisciplineEnrollment> allDE = repository.GetAllDE();

                    foreach (var item in allDE)
                    {
                        Console.WriteLine("----------------------------------");
                        Console.WriteLine($"ID: {item.ID}");
                        Console.WriteLine($"SUB: {item.SUB}");
                        Console.WriteLine($"Disciplina: {item.Sigla_Disciplina}");
                        Console.WriteLine($"Matrícula: {item.Matricula}");
                        Console.WriteLine($"Ano: {item.Ano}");
                        Console.WriteLine($"Semestre: {item.Semestre}");
                        Console.WriteLine($"Nota 1: {item.Nota1}");
                        Console.WriteLine($"Nota 2: {item.Nota2}");
                        Console.WriteLine($"Faltas: {item.Faltas}");
                        Console.WriteLine($"Média final: {item.MediaFinal}");
                        Console.WriteLine($"Situação: {item.Situacao}");
                    }

                    Console.WriteLine("----------------------------------");

                    Pausar();
                    break;
                }

            case 5:
                {
                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    DisciplineEnrollment de = new DisciplineEnrollment(sigla, matricula, ano, semestre);

                    bool result = repository.DeleteDE(de);

                    if (result)
                    {
                        Console.WriteLine("Registro excluido");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao excluir registro");
                    }

                    Pausar();
                    break;
                }

            case 6:
                {
                    Console.Write($"Nota {(option == 6 ? 1 : 2)}: ");
                    decimal nota = decimal.Parse(Console.ReadLine());

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    bool result;
                        result = repository.RegisterGrade1(nota, sigla, matricula, ano, semestre);

                    if (result)
                    {
                        Console.WriteLine("Nota registrada!");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao registrar nota.");
                    }

                    Pausar();
                    break;
                }
            case 7:
                {
                    Console.Write($"Nota {(option == 6 ? 1 : 2)}: ");
                    decimal nota = decimal.Parse(Console.ReadLine());

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    bool result;

                        result = repository.RegisterGrade2(nota, sigla, matricula, ano, semestre);

                    if (result)
                    {
                        Console.WriteLine("Nota registrada!");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao registrar nota.");
                    }
                    Pausar();
                    break;
                }

            case 8:
                {
                    Console.Write("Número de faltas: ");
                    int faltas = int.Parse(Console.ReadLine());

                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    bool result = repository.RegisterAbsences(faltas, sigla, matricula, ano, semestre);

                    if (result)
                    {
                        Console.WriteLine("Faltas registradas");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao registrar faltas");
                    }

                    Pausar();
                    break;
                }

            case 9:
                {
                    Console.Write("Sigla da disciplina: ");
                    string sigla = Console.ReadLine();

                    Console.Write("Matrícula: ");
                    int matricula = int.Parse(Console.ReadLine());

                    Console.Write("Ano: ");
                    int ano = int.Parse(Console.ReadLine());

                    Console.Write("Semestre: ");
                    int semestre = int.Parse(Console.ReadLine());

                    DisciplineEnrollment de = new DisciplineEnrollment(sigla, matricula, ano, semestre);

                    bool result = repository.UpdateSituation(de);

                    if (result)
                    {
                        Console.WriteLine("Situação atualizada");
                    }
                    else
                    {
                        Console.WriteLine("Erro ao atualizar situação");
                    }

                    Pausar();
                    break;
                }

            case 0:
                break;

            default:
                Console.WriteLine("Opção inválida!");
                Pausar();
                break;
        }

    } while (option != 0);
}



void Pausar()
{
    Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();
}
