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

    }
}