using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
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

        public bool SP_CadastrarAluno(Student student)
        {
            try 
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarAluno2 @Nome, @CPF";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);
                command.ExecuteNonQuery();
                return true;
            }
            catch(Exception ex)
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
