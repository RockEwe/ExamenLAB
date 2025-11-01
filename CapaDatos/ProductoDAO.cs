using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Entidades;


namespace CapaDatos
{
    public class ProductoDAO
    {
        public static List<Producto> ObtenerTodos()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Producto", con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Producto p = new Producto
                    {
                        IdProducto = (int)dr["IdProducto"],
                        Nombre = dr["Nombre"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        Cantidad = (int)dr["Cantidad"],
                        IdCategoria = (int)dr["IdCategoria"],
                        IdProveedor = (int)dr["IdProveedor"]
                    };
                    lista.Add(p);
                }
            }
            return lista;
        }

        public static void Agregar(Producto p)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Producto (Nombre, Precio, Cantidad, IdCategoria, IdProveedor) VALUES (@n, @p, @c, @cat, @prov)", con);
                cmd.Parameters.AddWithValue("@n", p.Nombre);
                cmd.Parameters.AddWithValue("@p", p.Precio);
                cmd.Parameters.AddWithValue("@c", p.Cantidad);
                cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
                cmd.Parameters.AddWithValue("@prov", p.IdProveedor);
                cmd.ExecuteNonQuery();
            }
        }
        public static void Modificar(Producto p)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Producto SET Nombre = @n, Precio = @p, Cantidad = @c, IdCategoria = @cat, IdProveedor = @prov WHERE IdProducto = @id", con);
                cmd.Parameters.AddWithValue("@n", p.Nombre);
                cmd.Parameters.AddWithValue("@p", p.Precio);
                cmd.Parameters.AddWithValue("@c", p.Cantidad);
                cmd.Parameters.AddWithValue("@cat", p.IdCategoria);
                cmd.Parameters.AddWithValue("@prov", p.IdProveedor);
                cmd.Parameters.AddWithValue("@id", p.IdProducto);
                cmd.ExecuteNonQuery();
            }
        }
        public static void Eliminar(int idProducto)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Producto WHERE IdProducto = @id", con);
                cmd.Parameters.AddWithValue("@id", idProducto);
                cmd.ExecuteNonQuery();
            }
        }


    }
}
