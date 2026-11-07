using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class Articulo
    {
        public string IdProducto { get; set; }
        public string Descripcion { get; set; }
        public double Costo { get; set; }
        public double PrecioA { get; set; }
        public double PrecioB { get; set; }
        public double PrecioC { get; set; }
        public double PrecioD { get; set; }
        public double PrecioE { get; set; }
        public string CategoriaNombre { get; set; }
        public double Stock { get; set; }
        public string Suplidor { get; set; }
        public string NombreEmpresa { get; set; }
        public string Barcode { get; set; }
        public int Reorden { get; set; }
        public double Impuesto { get; set; }
        public byte[] Foto { get; set; }
    }

    public class SucursalStock
    {
        public string IdSucursal { get; set; }
        public string NombreDeSucursal { get; set; }
        public double Stock { get; set; }
    }

    public class Oferta
    {
        public double OfertaCantPorCompra { get; set; }
        public double CantidadOfertada { get; set; }
        public string FechaDesde { get; set; }
        public string FechaFin { get; set; }
        public double PrecioOferta { get; set; }
        public double Descuento { get; set; }
    }

    // Repositorio encargado de la base de datos
    public class ArticuloRepository
    {
        private string connectionString = cnn.db;

        public List<Articulo> BuscarTodos(string buscar)
        {
            var lista = new List<Articulo>();

            string query = @"SELECT A.IDPRODUCTO, A.PRODUCTONOMBRE, A.COSTO, A.PRECIOA, A.PRECIOB, A.PRECIOC, A.PRECIOD, A.PRECIOE, B.CategoriaNombre, A.Stock
                               FROM PRODUCTOS A
                              LEFT JOIN Categorias B ON A.CategoriaID = B.CategoriaID
                              WHERE A.ESTATUS = 1 AND A.PRODUCTONOMBRE LIKE '%' + @A1 + '%'
                              ORDER BY A.PRODUCTONOMBRE ASC";

            using (SqlConnection cxn = new SqlConnection(connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", buscar);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var art = new Articulo();

                            art.IdProducto = rdr["IDPRODUCTO"].ToString();
                            art.Descripcion = rdr["PRODUCTONOMBRE"].ToString();

                            double tmp;
                            art.Costo = double.TryParse(rdr["COSTO"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioA = double.TryParse(rdr["PRECIOA"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioB = double.TryParse(rdr["PRECIOB"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioC = double.TryParse(rdr["PRECIOC"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioD = double.TryParse(rdr["PRECIOD"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioE = double.TryParse(rdr["PRECIOE"].ToString(), out tmp) ? tmp : 0;

                            art.CategoriaNombre = rdr["CategoriaNombre"] == DBNull.Value ? string.Empty : rdr["CategoriaNombre"].ToString();

                            art.Stock = rdr["Stock"] == DBNull.Value ? 0 : (double.TryParse(rdr["Stock"].ToString(), out tmp) ? tmp : 0);

                            lista.Add(art);
                        }
                    }
                }
            }

            return lista;
        }

        public Articulo ObtenerUnArticulo(string idArticulo)
        {
            const string query = @"SELECT A.IDPRODUCTO, A.PRODUCTONOMBRE, A.COSTO, A.PRECIOA, A.PRECIOB,
                                          A.PRECIOC, A.PRECIOD, A.PRECIOE, A.IMPUESTO, A.STOCK,
                                          A.BARCODE, A.FOTO, A.REORDEN, A.SUPLIDORID, B.NOMBREEMPRESA
                                     FROM PRODUCTOS A
                                LEFT JOIN PROVEEDORES B ON A.SUPLIDORID = B.IDPROVEEDOR
                                    WHERE A.IDPRODUCTO = @A1 AND A.ESTATUS = 1";

            using (SqlConnection cxn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", idArticulo);
                cxn.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                    {
                        return null;
                    }

                    double amount;
                    int integerAmount;
                    return new Articulo
                    {
                        IdProducto = rdr["IDPRODUCTO"].ToString(),
                        Descripcion = rdr["PRODUCTONOMBRE"].ToString(),
                        Costo = double.TryParse(rdr["COSTO"].ToString(), out amount) ? amount : 0,
                        PrecioA = double.TryParse(rdr["PRECIOA"].ToString(), out amount) ? amount : 0,
                        PrecioB = double.TryParse(rdr["PRECIOB"].ToString(), out amount) ? amount : 0,
                        PrecioC = double.TryParse(rdr["PRECIOC"].ToString(), out amount) ? amount : 0,
                        PrecioD = double.TryParse(rdr["PRECIOD"].ToString(), out amount) ? amount : 0,
                        PrecioE = double.TryParse(rdr["PRECIOE"].ToString(), out amount) ? amount : 0,
                        Impuesto = double.TryParse(rdr["IMPUESTO"].ToString(), out amount) ? amount : 0,
                        Stock = double.TryParse(rdr["STOCK"].ToString(), out amount) ? amount : 0,
                        Barcode = rdr["BARCODE"] == DBNull.Value ? string.Empty : rdr["BARCODE"].ToString(),
                        Foto = rdr["FOTO"] == DBNull.Value ? null : (byte[])rdr["FOTO"],
                        Reorden = int.TryParse(rdr["REORDEN"].ToString(), out integerAmount) ? integerAmount : 0,
                        Suplidor = rdr["SUPLIDORID"] == DBNull.Value ? string.Empty : rdr["SUPLIDORID"].ToString(),
                        NombreEmpresa = rdr["NOMBREEMPRESA"] == DBNull.Value ? string.Empty : rdr["NOMBREEMPRESA"].ToString()
                    };
                }
            }
        }

        public List<Oferta> ObtenerOfertas(string articuloId)
        {
            var lista = new List<Oferta>();

            string query = @"SELECT * FROM ARTICULOS_OFERTAS WHERE IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var o = new Oferta();

                            double tmp;
                            o.OfertaCantPorCompra = rdr["OfertaCantPorCompra"] == DBNull.Value ? 0 : (double.TryParse(rdr["OfertaCantPorCompra"].ToString(), out tmp) ? tmp : 0);
                            o.CantidadOfertada = rdr["CantidadOfertada"] == DBNull.Value ? 0 : (double.TryParse(rdr["CantidadOfertada"].ToString(), out tmp) ? tmp : 0);
                            o.FechaDesde = rdr["FechaDesde"] == DBNull.Value ? string.Empty : rdr["FechaDesde"].ToString();
                            o.FechaFin = rdr["FechaFin"] == DBNull.Value ? string.Empty : rdr["FechaFin"].ToString();
                            o.PrecioOferta = rdr["PrecioOferta"] == DBNull.Value ? 0 : (double.TryParse(rdr["PrecioOferta"].ToString(), out tmp) ? tmp : 0);
                            o.Descuento = rdr["Descuento"] == DBNull.Value ? 0 : (double.TryParse(rdr["Descuento"].ToString(), out tmp) ? tmp : 0);

                            lista.Add(o);
                        }
                    }
                }
            }

            return lista;
        }

        public List<SucursalStock> ObtenerExistencias(string articuloId)
        {
            var lista = new List<SucursalStock>();

            string query = @"SELECT B.IDSUCURSAL, B.NOMBREDESUCURSAL, A.CANTIDAD
                               FROM StockSucursal A
                              LEFT JOIN SUCURSALES B ON B.IDSUCURSAL = A.IDALMACEN
                              WHERE A.IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var s = new SucursalStock();
                            s.IdSucursal = rdr["IDSUCURSAL"].ToString();
                            s.NombreDeSucursal = rdr["NOMBREDESUCURSAL"] == DBNull.Value ? string.Empty : rdr["NOMBREDESUCURSAL"].ToString();
                            double tmp;
                            s.Stock = rdr["CANTIDAD"] == DBNull.Value ? 0 : (double.TryParse(rdr["CANTIDAD"].ToString(), out tmp) ? tmp : 0);

                            lista.Add(s);
                        }
                    }
                }
            }

            return lista;
        }
    }
}
