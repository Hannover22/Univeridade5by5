using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Input;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();
                string query = "INSERT INTO Aluno_ (Nome, CPF) VALUES (@Nome, @CPF)";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool SP_CadastrarAluno(Student student, Phone phone)
        {
            try
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarAluno @Nome, @CPF";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);

                if (phone != null)
                {
                    string queryPhone = ", @pTELEFONE, @pTIPOTELEFONE";
                    SqlCommand commandPhone = new SqlCommand(query + queryPhone, Connection);
                    commandPhone.Parameters.AddWithValue("@pTELEFONE", phone.Number);
                    commandPhone.Parameters.AddWithValue("@pTIPOTELEFONE", phone.Type);
                }
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

            
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Aluno_";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Student student = new Student(
                        reader["RA"].GetHashCode(),
                        reader["Nome"].ToString(),
                        reader["CPF"].ToString()
                    );
                    students.Add(student);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return students;
        }


        public List<Student> GetAllStudentsAndPhone()
        {
            int ra = 0;
            List<Student> students = new List<Student>();
            List<Phone> phones = new List<Phone>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Aluno_ a LEFT JOIN Fone_ t ON a.RA = t.ID";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if (reader["Fone"] == DBNull.Value || reader["Tipo"] == DBNull.Value)
                    {
                        Student studentWithoutPhone = new Student(reader["RA"].GetHashCode(),
                            reader["Nome"].ToString(),
                            reader["CPF"].ToString()
                        );
                        students.Add(studentWithoutPhone);
                        continue;
                    }
                    Phone fone = new Phone(reader["Fone"].ToString(), reader["Tipo"].ToString());

                    if(ra == reader["RA"].GetHashCode())
                    {
                        students.Last().Phones.Add(fone);
                        continue;
                    }

                    Student studentWithPhone = new Student(reader["RA"].GetHashCode(),
                        reader["Nome"].ToString(),
                        reader["CPF"].ToString()
                    );

                    ra = reader["RA"].GetHashCode();
                    studentWithPhone.Phones.Add(fone);
                    students.Add(studentWithPhone);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return students;
        }

        public bool UpdateStudent(Student student)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE Aluno_ SET Nome = @Nome, CPF = @CPF WHERE RA = @RA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);
                command.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeleteStudent(int ra)
        {
            try
            {
                Connection.Open();
                string query = "DELETE FROM Fone_ WHERE ID = @RA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@RA", ra);
                command.ExecuteNonQuery();
                string query2 = "DELETE FROM Aluno_ WHERE RA = @RA";                
                SqlCommand command2 = new SqlCommand(query2, Connection);
                command2.Parameters.AddWithValue("@RA", ra);
                command2.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }
    }
}
