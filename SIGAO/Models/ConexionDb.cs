using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SIGAO.Models
{
    public class ConexionDb
    {
        private const string ConnectionString = "Server=localhost\\SQLEXPRESS;Database=SIGAO;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<PacienteReceptor> ObtenerPacientesDesdeDb()
        {
            var lista = new List<PacienteReceptor>();
            string query = "SELECT idPaciente, grupoSanguineo, factorRh, scoreUrgencia FROM PacientesReceptores";

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Enum.TryParse(reader["grupoSanguineo"].ToString(), out GrupoSanguineo grupo);
                            Enum.TryParse(reader["factorRh"].ToString(), out FactorRh rh);
                            double score = Convert.ToDouble(reader["scoreUrgencia"]);

                            var p = new PacienteReceptor(grupo, rh, score);
                            lista.Add(p);
                        }
                    }
                }
            }
            return lista;
        }

        public void InsertarPaciente(GrupoSanguineo grupo, FactorRh rh, double score)
        {
            string query = "INSERT INTO PacientesReceptores (idPaciente, grupoSanguineo, factorRh, scoreUrgencia, fechaInscripcion) VALUES (NEWID(), @grupo, @rh, @score, GETDATE())";

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@grupo", grupo.ToString());
                    cmd.Parameters.AddWithValue("@rh", rh.ToString());
                    cmd.Parameters.AddWithValue("@score", score);

                    conn.Open(); ;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ListarTodosLosPacientes()
        {
            string query = "SELECT idPaciente, grupoSanguineo, factorRh, scoreUrgencia, fechaInscripcion FROM PacientesReceptores ORDER BY scoreUrgencia DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("\n======================================================================");
                            Console.WriteLine("                LISTADO DE PACIENTES EN LISTA DE ESPERA               ");
                            Console.WriteLine("======================================================================");
                            Console.WriteLine(string.Format("{0,-38} | {1,-5} | {2,-9} | {3,-6}", "ID Paciente", "Grupo", "Factor Rh", "Score"));
                            Console.WriteLine("----------------------------------------------------------------------");

                            int contador = 0;
                            while (reader.Read())
                            {
                                contador++;
                                string id = reader["idPaciente"].ToString();
                                string grupo = reader["grupoSanguineo"].ToString();
                                string rh = reader["factorRh"].ToString();
                                double score = Convert.ToDouble(reader["scoreUrgencia"]);

                                Console.WriteLine(string.Format("{0,-38} | {1,-5} | {2,-9} | {3,-6}%", id, grupo, rh, score));
                            }

                            if (contador == 0)
                            {
                                Console.WriteLine("⚠️ No hay pacientes registrados en la base de datos actualmente.");
                            }
                            Console.WriteLine("======================================================================\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer la base de datos: {ex.Message}");
            }
        }
    }
}
