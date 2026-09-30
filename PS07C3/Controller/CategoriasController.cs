using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class CategoriasController
    {
        private readonly string _connectionString = cnn.db;
        #region Metodos para Categorías
        public List<CategoriaModel> ObtenerCategorias(string _categoria)
        {
            var lista = new List<CategoriaModel>(); // crea un objeto lista
            string query = @"SELECT CategoriaID, CategoriaNombre, Descripcion, Activo
                FROM Categorias WHERE CategoriaID =@A1
                AND Activo = @A2";
            using (var connection = new SqlConnection(_connectionString)) // le otorga la conexion a bd
            using (var command = new SqlCommand(query, connection)) // envia el script al motor de la bd
            {
                command.Parameters.AddWithValue("@A1", _categoria); // asigna el valor al parametro
                command.Parameters.AddWithValue("@A2", 1); // asigna el valor al parametro
                connection.Open(); // abre la conexion a la base de datos
                using (var reader = command.ExecuteReader()) // ejecuta el escript
                {
                    if (reader.Read()) // verifica que trajo data
                    {
                        lista.Add(new CategoriaModel // carga la data obtenida al modelo
                        {
                            CategoriaID = Convert.ToInt32(reader["CategoriaID"]), // asigna a cada columna del modelo la data de la tabla
                            CategoriaNombre = reader["CategoriaNombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Activo = Convert.ToInt32(reader["Activo"])
                        });
                    }
                }
            }
            return lista; // devuelve la data a la vista
        }

        public bool InsertarCategoria(CategoriaModel categoria)
        {
            string query = @"INSERT INTO Categorias (CategoriaID, CategoriaNombre, Descripcion, Activo)
                            VALUES (@CategoriaID, @CategoriaNombre, @Descripcion, @Activo";
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@CategoriaNombre", categoria.CategoriaNombre);
                command.Parameters.AddWithValue("@Descripcion", (object)categoria.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Activo", 1);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizaCategoria(CategoriaModel categoria)
        {
            string query = @"UPDATE Categorias
                           SET CategoriaNombre = @CategoriaNombre,
                                Descripcion = @Descripcion,
                                Activo = @Activo
                            FROM Categorias
                            WHERE CategoriaID = @CategoriaID";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@CategoriaNombre", categoria.CategoriaNombre);
                command.Parameters.AddWithValue("@Descripcion", (object)categoria.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Activo", 1);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool BorrarCategoria(CategoriaModel categoria)
        {
            string query = @"UPDATE Categorias
                           SET Activo = @Activo
                            FROM Categorias
                            WHERE CategoriaID = @CategoriaID";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@Activo", 0);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
        #endregion
        //Metodos para SubCategorias

        public List<CategoriaSubModel> ObtenerSubCategoria(string idCategoria, string subCategoria)
        {
            var lista = new List<CategoriaSubModel>(); // crea un objeto lista
            string query = @"SELECT ID, IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS
                FROM Categorias_Sub WHERE IDCATEGORIA = @IDCATEGORIA
                AND SUBCATEGORIA = @SUBCATEGORIA";
            using (var connection = new SqlConnection(_connectionString)) // le otorga la conexion a bd
            using (var command = new SqlCommand(query, connection)) // envia el script al motor de la bd
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", idCategoria); // asigna el valor al parametro
                command.Parameters.AddWithValue("@SUBCATEGORIA", subCategoria); // asigna el valor al parametro
                connection.Open(); // abre la conexion a la base de datos
                using (var reader = command.ExecuteReader()) // ejecuta el escript
                {
                    if (reader.Read()) // verifica que trajo data
                    {
                        lista.Add(new CategoriaSubModel // carga la data obtenida al modelo
                        {
                            IDCATEGORIA = reader["IDCATEGORIA"].ToString(),
                            SUBCATEGORIA = reader["SUBCATEGORIA"].ToString(),
                            NOMBRE = reader["NOMBRE"].ToString(),
                            ESTATUS = Convert.ToInt32(reader[
                            "ESTATUS"])
                        });
                    }
                }
            }
            return lista; // devuelve la data a la vista

        }

        public string BorrarSubCategoria(string _categoria, string _subcategoria)
        {
            string query = @"DELETE FROM Categorias_Sub
                            WHERE IDCATEGORIA = @IDCATEGORIA 
                                AND SUBCATEGORIA = @SUBCATEGORIA";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", _categoria);
                command.Parameters.AddWithValue("@SUBCATEGORIA", _subcategoria);

                connection.Open();
                command.ExecuteNonQuery();

                return "";
            }
        }

        public bool InsertarSubCategoria(CategoriaSubModel subCategoria)
        {
            string query = @"INSERT INTO Categorias_Sub (IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS)
                            VALUES (@IDCATEGORIA, @SUBCATEGORIA, @NOMBRE, @ESTATUS)";
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", (object)subCategoria.IDCATEGORIA ?? DBNull.Value);
                command.Parameters.AddWithValue("@SUBCATEGORIA", (object)subCategoria.SUBCATEGORIA ?? DBNull.Value);
                command.Parameters.AddWithValue("@NOMBRE", (object)subCategoria.NOMBRE ?? DBNull.Value);
                command.Parameters.AddWithValue("@ESTATUS", (object)subCategoria.ESTATUS ?? DBNull.Value);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
        //#endregion


        public List<CategoriaSubModel> BuscarSubCategoria(string idCategoria)
        {
            var lista = new List<CategoriaSubModel>(); // crea un objeto lista
            string query = @"SELECT ID, IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS
                FROM Categorias_Sub WHERE IDCATEGORIA = @IDCATEGORIA";
            using (var connection = new SqlConnection(_connectionString)) // le otorga la conexion a bd
            using (var command = new SqlCommand(query, connection)) // envia el script al motor de la bd
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", idCategoria); // asigna el valor al parametro
                connection.Open(); // abre la conexion a la base de datos
                using (var reader = command.ExecuteReader()) // ejecuta el escript
                {
                    if (reader.Read()) // verifica que trajo data
                    {
                        lista.Add(new CategoriaSubModel // carga la data obtenida al modelo
                        {
                            IDCATEGORIA = reader["CategoriaID"].ToString(),
                            SUBCATEGORIA = reader["SUBCATEGORIA"].ToString(),
                            NOMBRE = reader["NOMBRE"].ToString(),
                            ESTATUS = Convert.ToInt32(reader["ESTATUS"])
                        });
                    }
                }
            }
            return lista; // devuelve la data a la vista

        }

    }

}