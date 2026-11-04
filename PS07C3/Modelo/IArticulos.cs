using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public interface IArticuloView
    {
        void MostrarArticulos(List<ArticuloModel> articulos);
        void MostrarExistencias(List<SucursalStockModel> existencias);
        void MostrarOfertas(List<OfertaModel> ofertas);
        void MostrarUnArticulo(ArticuloModel articulo);
        void MostrarInventario(List<SucursalStockModel> existencias);
        void MostrarOfertasArticulo(List<OfertaModel> ofertas);
        void LimpiarDetalles();
        void LimpiarFormulario();
    }
}
