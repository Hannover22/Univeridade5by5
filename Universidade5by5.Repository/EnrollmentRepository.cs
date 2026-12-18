using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class EnrollmentRepository
    {
        public SqlConnection Connection { get; set; }

        public EnrollmentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertMatricula(Enrollment matricula)
        {
            try
            {
                Connection.Open();
                string query = "INSERT INTO Matricula_ ( Aluno, Ano, Semestre, Condicao) VALUES(@Aluno, @Ano, @Semestre, @Condicao)";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Aluno", matricula.Aluno);
                command.Parameters.AddWithValue("@Ano", matricula.Ano);
                command.Parameters.AddWithValue("@Semestre", matricula.Semestre);
                command.Parameters.AddWithValue("@Condicao", matricula.Situacao);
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

        public bool UpdateMatricula(Enrollment matricula)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE Matricula_ SET Aluno = @Aluno, Condicao = @Condicao WHERE Codigo = @Id";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Id", matricula.Codigo);
                command.Parameters.AddWithValue("@Aluno", matricula.Aluno);
                command.Parameters.AddWithValue("@Condicao", matricula.Situacao);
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

        public List<Enrollment> GetAllMatriculas()
        {
            List<Enrollment> matriculas = new List<Enrollment>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Matricula_";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Enrollment matricula = new Enrollment(
                        Convert.ToInt32(reader["Codigo"]),
                        Convert.ToInt32(reader["Aluno"]),
                        Convert.ToInt32(reader["Ano"]),
                        Convert.ToInt32(reader["Semestre"]),
                        Convert.ToChar(reader["Condicao"])
                    );
                    matriculas.Add(matricula);
                }
                command.ExecuteNonQuery();
                return matriculas;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return matriculas;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool InativeMatricula(int id)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE Matricula_ SET Condicao = 'I' WHERE Codigo = @Id";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Id", id);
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
    }
}
