using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Entidades;



namespace CapaDatos
{
    public class PacienteDAO
    {
        private Conexion conexion = new Conexion();

        public DataTable MostrarPacientes()
        {
            SqlCommand comando = new SqlCommand("SELECT * FROM Pacientes", Conexion.ObtenerConexion());
            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void InsertarPaciente(Paciente paciente)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open(); 

                SqlCommand comando = new SqlCommand(
                    "INSERT INTO Pacientes (Nombre, Raza, Edad, Dueño, Telefono) VALUES (@Nombre, @Raza, @Edad, @Dueño, @Telefono)", conn);

                comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                comando.Parameters.AddWithValue("@Raza", paciente.Raza);
                comando.Parameters.AddWithValue("@Edad", paciente.Edad);
                comando.Parameters.AddWithValue("@Dueño", paciente.Dueño);
                comando.Parameters.AddWithValue("@Telefono", paciente.Telefono);

                comando.ExecuteNonQuery();
            }
        }

        public void ModificarPaciente(Paciente paciente)
        {
            SqlCommand comando = new SqlCommand("UPDATE Pacientes SET Nombre=@Nombre, Raza=@Raza, Edad=@Edad, Dueño=@Dueño, Telefono=@Telefono WHERE IdPaciente=@Id", Conexion.ObtenerConexion());
            comando.Parameters.AddWithValue("@Id", paciente.IdPaciente);
            comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
            comando.Parameters.AddWithValue("@Raza", paciente.Raza);
            comando.Parameters.AddWithValue("@Edad", paciente.Edad);
            comando.Parameters.AddWithValue("@Dueño", paciente.Dueño);
            comando.Parameters.AddWithValue("@Telefono", paciente.Telefono);
            comando.ExecuteNonQuery();
       
        }

        public void EliminarPaciente(int id)
        {
            SqlCommand comando = new SqlCommand("DELETE FROM Pacientes WHERE IdPaciente=@Id", Conexion.ObtenerConexion());
            comando.Parameters.AddWithValue("@Id", id);
            comando.ExecuteNonQuery();
        }
    }
}
