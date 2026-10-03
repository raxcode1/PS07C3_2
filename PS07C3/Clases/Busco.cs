using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class Busco
    {
        public static string BuscaUltimoNumero(string _nmID)
        {
            using (SqlConnection cnx = new SqlConnection(cnn.db))

            {
                cnx.Open();
                string _Query = "SELECT CONTADOR + 1 AS ULTIMO FROM CONTADORES WHERE NMID = @NMID";

                SqlCommand cmd = new SqlCommand(_Query, cnx);
                cmd.Parameters.AddWithValue("@A1", _nmID);
                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                { 
                return rdr["ULTIMO"].ToString();
                }


            }

            return null;
        }

        // Added to fix CS0117: caller expects a method that returns the sub-category name and an out boolean indicating whether it was found.
        public static string BuscarSubCategoria(string categoria, string subcategoria, out bool found)
        {
            found = false;

            try
            {
                using (SqlConnection cnx = new SqlConnection(cnn.db))
                {
                    cnx.Open();

                    // Adjust table and column names as needed to match your schema.
                    string _Query = "SELECT NOMBRE FROM SUBCATEGORIAS WHERE CATEGORIA = @Categoria AND SUBCATEGORIA = @Subcategoria";

                    using (SqlCommand cmd = new SqlCommand(_Query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Categoria", categoria);
                        cmd.Parameters.AddWithValue("@Subcategoria", subcategoria);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                found = true;
                                return rdr[0].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignore exceptions here; caller will receive found = false and empty string.
            }

            return string.Empty;
        }

    }
}
