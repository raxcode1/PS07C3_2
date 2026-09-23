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

    }
}
