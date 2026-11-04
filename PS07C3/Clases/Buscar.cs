using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class Buscar
    {
        public static string BuscaUltimoNumero(string _nmID)
        {
            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                cnx.Open(); // abre la base de datos
                string _Query = "SELECT CONTADOR + 1 AS ULTIMO FROM SECUENCIAS WHERE ID = @A1";

                SqlCommand cmd = new SqlCommand(_Query, cnx);  // envia el script al servidor
                cmd.Parameters.AddWithValue("@A1", _nmID);
                SqlDataReader rdr = cmd.ExecuteReader();  // ejecuta el query en el servidor

                if (rdr.Read()) // pregunta si el contenedor trajo informacion
                {
                    return rdr["ULTIMO"].ToString();
                }
            }

            return null;
        }

        public static void BorrarSubcategoria(string _categoria)
        {
            string _query = @"DELETE FROM Categorias_Sub  WHERE IDCATEGORIA = @IDCATEGORIA";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@IDCATEGORIA", _categoria);

                cmd.ExecuteNonQuery();
            }
        }

        public static string BuscarSubCategoria(string idCategoria, string subCategoria, out bool found)
        {
            found = false;
            string nombreSubCategoria = string.Empty;
            string query = @"SELECT NOMBRE 
                       FROM Categorias_Sub 
                      WHERE IDCATEGORIA = @IDCATEGORIA 
                        AND SUBCATEGORIA = @SUBCATEGORIA";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cnx))
            {
                cmd.Parameters.AddWithValue("@IDCATEGORIA", idCategoria);
                cmd.Parameters.AddWithValue("@SUBCATEGORIA", subCategoria);

                cnx.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        found = true;
                        nombreSubCategoria = rdr["NOMBRE"].ToString();
                    }
                }
            }

            return nombreSubCategoria;
        }

        public static string Suplidor(string _suplidor)
        {
            string _query = @"SELECT NombreEmpresa FROM PROVEEDORES WHERE IDproveedor = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _suplidor);
                SqlDataReader rs = cmd.ExecuteReader();

                if (rs.Read())
                {
                    return rs["NombreEmpresa"].ToString();
                }
            }
            return null;

        }

        public static string Categorias(string _categoria)
        {
            string _query = @"SELECT CategoriaNombre FROM CATEGORIAS WHERE CategoriaID = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _categoria);
                SqlDataReader rs = cmd.ExecuteReader();

                if (rs.Read())
                {
                    return rs["CategoriaNombre"].ToString();
                }

                return null;
            }
        }

        public static string SubCategorias(string _categoria, string _subcategoria)
        {
            string _query = @"SELECT NOMBRE
                                FROM CATEGORIAS_SUB
                               WHERE IDCategoria = @A1
                                 AND SUBCATEGORIA = @A2";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _categoria);
                cmd.Parameters.AddWithValue("@A2", _subcategoria);
                SqlDataReader rs = cmd.ExecuteReader();

                if (rs.Read())
                {
                    return rs["NOMBRE"].ToString();
                }
            }
            return null;
        }

        public static string SubCategorias_Especifica(string _categoria, string _subcategoria, string _especifica)
        {
            string _query = @"SELECT NOMBRE 
                        FROM CATEGORIAS_SUB_ESPECIFICA 
                        WHERE IDCategoria = @A1 
                          AND SUBCATEGORIA = @A2 
                          AND ESPECIFICA = @A3";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _categoria);
                cmd.Parameters.AddWithValue("@A2", _subcategoria);
                cmd.Parameters.AddWithValue("@A3", _especifica);
                SqlDataReader rs = cmd.ExecuteReader();

                if (rs.Read())
                {
                    return rs["NOMBRE"].ToString();
                }
            }

            return null;
        }

        public static string Sucursales(string _sucursal, out bool found)
        {
            found = false;
            string _query = @"SELECT NombreDeSucursal
                                FROM Sucursales 
                               WHERE IDsucursal = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                SqlCommand cmd = new SqlCommand(_query, cnx);
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _sucursal);
                SqlDataReader rs = cmd.ExecuteReader();

                if (rs.Read())
                {
                    found = true;
                    return rs["NombreDeSucursal"].ToString();
                }
            }
            return null;
        }

        public static void ActualizaSecuenciaInventario(string _id, string _secuencia)
        {
            string query = @"UPDATE SECUENCIAS SET CONTADOR = @A2 WHERE ID = @A1";

            using (SqlConnection cx = new SqlConnection(cnn.db))
            {
                cx.Open();

                SqlCommand cmd = new SqlCommand(query, cx);
                cmd.Parameters.AddWithValue("@A1", _id);
                cmd.Parameters.AddWithValue("@A2", _secuencia);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }

        public static void ActualizaSecuenciaInventario(string _id, string _secuencia)
        {
            string query = @"UPDATE SECUENCIAS SET CONTADOR = @A2 WHERE ID = @A1";

            using (SqlConnection con = new SqlConnection(cnn.db))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@A1", _id);
                cmd.Parameters.AddWithValue("@A2", _secuencia);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }
    }
}