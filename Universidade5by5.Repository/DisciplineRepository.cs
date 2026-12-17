using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Universidade5by5.Data;
using Universidade5by5.Models;
namespace Universidade5by5.Repository
{
    public class DisciplineRepository
    {
        public SqlConnection Connection { get; set; }

        public DisciplineRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertDiscipline(Discipline discipline)
        {
            try
            {
                Connection.Open();
                string query = "INSERT INTO Disciplina_ (SIGLA, Nome, Ementa, Carga_Horaria) VALUES (@SIGLA, @Nome, @Ementa, @CargaHoraria)";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SIGLA", discipline.Sigla);
                command.Parameters.AddWithValue("@Nome", discipline.Nome);
                command.Parameters.AddWithValue("@Ementa", discipline.Ementa);
                command.Parameters.AddWithValue("@CargaHoraria", discipline.CargaHoraria);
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

        public List<Discipline> GetAllDisciplines()
        {
            List<Discipline> disciplines = new List<Discipline>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Disciplina_";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string sigla = reader["SIGLA"].ToString();
                    string nome = reader["Nome"].ToString();
                    string ementa = reader["Ementa"].ToString();
                    int cargaHoraria = Convert.ToInt32(reader["Carga_Horaria"]);
                    Discipline discipline = new Discipline(sigla, nome, ementa, cargaHoraria);
                    disciplines.Add(discipline);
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
            return disciplines;
        }

        public bool UpdateDiscipline(Discipline discipline)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE Disciplina_ SET Nome = @Nome, Ementa = @Ementa, Carga_Horaria = @CargaHoraria WHERE SIGLA = @SIGLA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SIGLA", discipline.Sigla);
                command.Parameters.AddWithValue("@Nome", discipline.Nome);
                command.Parameters.AddWithValue("@Ementa", discipline.Ementa);
                command.Parameters.AddWithValue("@CargaHoraria", discipline.CargaHoraria);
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

        public bool DeleteDiscipline(string sigla)
        {
            try
            {
                Connection.Open();
                string query = "DELETE FROM Disciplina_ WHERE SIGLA = @SIGLA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SIGLA", sigla);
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
