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

            string query = @"SELECT A.IDPRODUCTO, A.DESCRIPCION, A.COSTO, A.PRECIOA, A.PRECIOB, A.PREIOC, A.PRECIOD, A.PRECIOE, B.CategoriaNombre, A.Stock
                               FROM PRODUCTOS A
                              LEFT JOIN Categorias B ON A.Categoria = B.categoria
                              WHERE A.ESTATUS = 1 AND A.DESCRIPCION LIKE '%' + @A1 + '%'
                              ORDER BY A.DESCRIPCION ASC";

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
                            art.Descripcion = rdr["DESCRIPCION"].ToString();

                            double tmp;
                            art.Costo = double.TryParse(rdr["COSTO"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioA = double.TryParse(rdr["PRECIOA"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioB = double.TryParse(rdr["PRECIOB"].ToString(), out tmp) ? tmp : 0;
                            art.PrecioC = double.TryParse(rdr["PREIOC"].ToString(), out tmp) ? tmp : 0;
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

            string query = @"SELECT B.IDSUCURSAL, B.NOMBREDSUCURSAL, A.STOCK
                               FROM ALMACENSTOCK A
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
                            s.NombreDeSucursal = rdr["NOMBREDSUCURSAL"] == DBNull.Value ? string.Empty : rdr["NOMBREDSUCURSAL"].ToString();
                            double tmp;
                            s.Stock = rdr["STOCK"] == DBNull.Value ? 0 : (double.TryParse(rdr["STOCK"].ToString(), out tmp) ? tmp : 0);

                            lista.Add(s);
                        }
                    }
                }
            }

            return lista;
        }

        public Articulo ObtenerUnArticulo(string idArticulo)
        {
            string query = @"SELECT A.IDPRODUCTO, A.DESCRIPCION, A.COSTO, A.PRECIOA, A.PRECIOB,
                                    A.PRECIOC, A.PRECIOD, A.PRECIOE, A.IMPUESTO, A.STOCK, A.BARCODE,
                                    A.FOTO, A.REORDEN, A.SUPLIDOR, B.NOMBREEMPRESA
                               FROM PRODUCTOS A
                             LEFT JOIN PROVEEDORES B ON A.SUPLIDOR = B.IDPROVEEDOR
                                 WHERE A.IDPRODUCTO = @A1
                                    AND A.ESTATUS = 1";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                { 
                    cmd.Parameters.AddWithValue("@A1", idArticulo);
                    using (SqlDataReader rcd = cmd.ExecuteReader())
                    {
                        if (rcd.Read())
                        {
                            return new Articulo
                            {
                                IdProducto = rcd["IDPRODUCTO"].ToString(),
                                Descripcion = rcd["DESCRIPCION"].ToString(),
                                Suplidor = rcd["SUPLIDOR"].ToString(),
                                NombreEmpresa = rcd["NOMBREEMPRESA"].ToString(),
                                Costo = Convert.ToDouble(rcd["COSTO"]),
                                Impuesto = Convert.ToDouble(rcd["IMPUESTO"]),
                                Barcode = rcd["BARCODE"].ToString(),
                                Reorden = Convert.ToInt32(rcd["REORDEN"]),
                                PrecioA = Convert.ToDouble(rcd["PRECIOA"]),
                                PrecioB = Convert.ToDouble(rcd["PRECIOB"]),
                                PrecioC = Convert.ToDouble(rcd["PREIOC"]),
                                PrecioD = Convert.ToDouble(rcd["PRECIOD"]),
                                PrecioE = Convert.ToDouble(rcd["PRECIOE"]),
                                Stock = Convert.ToDouble(rcd["STOCK"]),
                                Foto = rcd["FOTO"] == DBNull.Value ? null : (byte[])rcd["FOTO"]
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
