using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Universidade5by5.Data;
using Universidade5by5.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Universidade5by5.Repository
{
    public class DERepository
    {
        public int faltas = 0;
        public decimal MediaFinal = 0;
        public SqlConnection Connection { get; set; }
        public DERepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertDE(DisciplineEnrollment de)
        {
            try
            {
                Connection.Open();
                string query = "INSERT INTO DisciplinaMatricula_ (SUB, Faltas, Sigla_Disciplina, Matricula, Ano, Semestre) VALUES (@SUB, @Faltas, @Disciplina, @Matricula, @Ano, @Semestre)";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SUB", de.SUB);
                command.Parameters.AddWithValue("@Faltas", de.Faltas);
                command.Parameters.AddWithValue("@Ano", de.Ano);
                command.Parameters.AddWithValue("@Semestre", de.Semestre);
                command.Parameters.AddWithValue("@Disciplina", de.Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", de.Matricula);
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

        public bool InsertBasicDE(DisciplineEnrollment de)
        {
            try
            {
                Connection.Open();
                string query = "INSERT INTO DisciplinaMatricula_ (Sigla_Disciplina, Matricula, Ano, Semestre) VALUES(@Sigla_Disciplina, @Matricula, @Ano, @Semestre)";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Sigla_Disciplina", de.Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", de.Matricula);
                command.Parameters.AddWithValue("@Ano", de.Ano);
                command.Parameters.AddWithValue("@Semestre", de.Semestre);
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

        public bool UpdateDE(DisciplineEnrollment de)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE DisciplinaMatricula_ SET SUB = @SUB,Nota1 = @Nota1, Nota2 = @Nota2, Faltas = @Faltas, Situacao = @Situacao, MediaFinal = @MediaFinal " +
                    "WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula AND Ano = @Ano AND Semestre = @Semestre;";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Sigla_Disciplina", de.Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", de.Matricula);
                command.Parameters.AddWithValue("@SUB", de.SUB);
                command.Parameters.AddWithValue("@Ano", de.Ano);
                command.Parameters.AddWithValue("@Semestre", de.Semestre);
                command.Parameters.AddWithValue("@Nota1", de.Nota1);
                command.Parameters.AddWithValue("@Nota2", de.Nota2);
                command.Parameters.AddWithValue("@Faltas", de.Faltas);
                command.Parameters.AddWithValue("@Situacao", de.Situacao);
                command.Parameters.AddWithValue("@MediaFinal", de.MediaFinal);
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

        public List<DisciplineEnrollment> GetAllDE()
        {
            List<DisciplineEnrollment> des = new List<DisciplineEnrollment>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM DisciplinaMatricula_";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    DisciplineEnrollment de = new DisciplineEnrollment(
                        reader.IsDBNull(reader.GetOrdinal("SUB")) ? 0 : Convert.ToInt32(reader["SUB"]),
                        reader.IsDBNull(reader.GetOrdinal("Nota1")) ? 0m : Convert.ToDecimal(reader["Nota1"]),
                        reader.IsDBNull(reader.GetOrdinal("Nota2")) ? 0m : Convert.ToDecimal(reader["Nota2"]),
                        reader.IsDBNull(reader.GetOrdinal("Faltas")) ? 0 : Convert.ToInt32(reader["Faltas"]),
                        Convert.ToString(reader["Situacao"]),
                        reader.IsDBNull(reader.GetOrdinal("MediaFinal")) ? 0m : Convert.ToDecimal(reader["MediaFinal"]),
                        Convert.ToString(reader["Sigla_Disciplina"]),
                        Convert.ToInt32(reader["Matricula"]),
                        Convert.ToInt32(reader["Ano"]),
                        Convert.ToInt32(reader["Semestre"])
                    );
                    des.Add(de);
                }
                command.ExecuteNonQuery();
                return des;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return des;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeleteDE(DisciplineEnrollment de)
        {
            try
            {
                Connection.Open();
                string query = "DELETE FROM DisciplinaMatricula_ WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";

                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Sigla_Disciplina", de.Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", de.Matricula);
                command.Parameters.AddWithValue("@Ano", de.Ano);
                command.Parameters.AddWithValue("@Semestre", de.Semestre);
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

        public bool RegisterGrade1(decimal nota1, string Sigla_Disciplina, int Matricula, int Ano, int Semestre)
        {
            this.MediaFinal += nota1 / 2;
            try
            {
                Connection.Open();
                string query = "UPDATE DisciplinaMatricula_ SET Nota1 = @Nota1, MediaFinal = @MediaFinal WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Nota1", nota1);
                command.Parameters.AddWithValue("@MediaFinal", this.MediaFinal);
                command.Parameters.AddWithValue("@Sigla_Disciplina", Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", Matricula);
                command.Parameters.AddWithValue("@Ano", Ano);
                command.Parameters.AddWithValue("@Semestre", Semestre);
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

        public bool RegisterGrade2(decimal nota2, string Sigla_Disciplina, int Matricula, int Ano, int Semestre)
        {
            this.MediaFinal += nota2 / 2;
            try
            {
                Connection.Open();
                string query = "UPDATE DisciplinaMatricula_ SET Nota2 = @Nota2, MediaFinal = @MediaFinal WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Nota2", nota2);
                command.Parameters.AddWithValue("@MediaFinal", this.MediaFinal);
                command.Parameters.AddWithValue("@Sigla_Disciplina", Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", Matricula);
                command.Parameters.AddWithValue("@Ano", Ano);
                command.Parameters.AddWithValue("@Semestre", Semestre);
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

        public bool RegisterAbsences(int faltas, string Sigla_Disciplina, int Matricula, int Ano, int Semestre)
        {
            int totalFaltas = this.faltas + faltas;
            int carga_horaria = 0;
            try
            {
                Connection.Open();
                string query1 = "SELECT Carga_Horaria FROM Disciplina_ WHERE SIGLA = @SIGLA";
                SqlCommand command1 = new SqlCommand(query1, Connection);
                command1.Parameters.AddWithValue("@SIGLA", Sigla_Disciplina);
                SqlDataReader reader = command1.ExecuteReader();
                while (reader.Read())
                {
                    carga_horaria = Convert.ToInt32(reader["Carga_Horaria"]);
                }
                reader.Close();

                totalFaltas += carga_horaria/20;
                string query = "UPDATE DisciplinaMatricula_ SET Faltas = @Faltas WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Faltas", this.faltas+1);
                command.Parameters.AddWithValue("@Sigla_Disciplina", Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", Matricula);
                command.Parameters.AddWithValue("@Ano", Ano);
                command.Parameters.AddWithValue("@Semestre", Semestre);
                command.ExecuteNonQuery();
                this.faltas = totalFaltas;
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

        public bool UpdateSituation(DisciplineEnrollment de)
        {
            decimal MediaFinal = 0;
            int carga_horaria = 0;
            try
            {
                Connection.Open();
                string query1 = "SELECT Carga_Horaria FROM Disciplina_ WHERE SIGLA = @SIGLA";
                SqlCommand command1 = new SqlCommand(query1, Connection);
                command1.Parameters.AddWithValue("@SIGLA", de.Sigla_Disciplina);
                SqlDataReader reader = command1.ExecuteReader();
                while (reader.Read())
                {
                    carga_horaria = Convert.ToInt32(reader["Carga_Horaria"]);
                }
                reader.Close(); 

                string query2 = "SELECT MediaFinal FROM DisciplinaMatricula_ WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";
                SqlCommand command2 = new SqlCommand(query2, Connection);
                command2.Parameters.AddWithValue("@Sigla_Disciplina", de.Sigla_Disciplina);
                command2.Parameters.AddWithValue("@Matricula", de.Matricula);
                command2.Parameters.AddWithValue("@Ano", de.Ano);
                command2.Parameters.AddWithValue("@Semestre", de.Semestre);
                SqlDataReader reader2 = command2.ExecuteReader();
                while (reader2.Read())
                {
                    MediaFinal += Convert.ToDecimal(reader2["MediaFinal"]);
                }
                reader2.Close();

                string query = "UPDATE DisciplinaMatricula_ SET Situacao = @Situacao WHERE Sigla_Disciplina = @Sigla_Disciplina AND Matricula = @Matricula " +
                    "AND Ano = @Ano AND Semestre = @Semestre";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@Sigla_Disciplina", de.Sigla_Disciplina);
                command.Parameters.AddWithValue("@Matricula", de.Matricula);
                command.Parameters.AddWithValue("@Ano", de.Ano);
                command.Parameters.AddWithValue("@Semestre", de.Semestre);
                Console.WriteLine($"MediaFinal: {MediaFinal}");
                if (MediaFinal >= 6 && de.Faltas * (carga_horaria / 20) < carga_horaria * 0.25)
                {
                    command.Parameters.AddWithValue("@Situacao", "Aprovado");
                }
                else
                {
                    command.Parameters.AddWithValue("@Situacao", "Reprovado");
                }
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
