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
                // Cambiar contadores por secuencia, contadores parece no existir en el proyecto!

                using (SqlCommand cmdBusca = new SqlCommand(_Query, cnx))
                {
                    SqlParameter sqlParameter1 = cmdBusca.Parameters.AddWithValue("@NMID", _nmID);
                    SqlParameter sqlParameter = sqlParameter1;
                    using (SqlDataReader rdr = cmdBusca.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            return rdr["ULTIMO"].ToString();
                        }
                    }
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

                    // Use the same table and column names used elsewhere in the project (Categorias_Sub)
                    // Compare trimmed and lower-cased values to avoid mismatches due to spaces or case.
                    string _Query = "SELECT NOMBRE FROM Categorias_Sub " +
                                    "WHERE LOWER(LTRIM(RTRIM(CAST(IDCATEGORIA AS VARCHAR(50))))) = @CATEGORIA " +
                                    "AND LOWER(LTRIM(RTRIM(SUBCATEGORIA))) = @SUBCATEGORIA";

                    using (SqlCommand cmdSub = new SqlCommand(_Query, cnx))
                    {
                        // Prepare safe comparison values
                        var catParam = (categoria ?? string.Empty).Trim().ToLower();
                        var subParam = (subcategoria ?? string.Empty).Trim().ToLower();

                        cmdSub.Parameters.AddWithValue("@CATEGORIA", catParam);
                        cmdSub.Parameters.AddWithValue("@SUBCATEGORIA", subParam);

                        using (SqlDataReader rdr = cmdSub.ExecuteReader())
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

    }
}
