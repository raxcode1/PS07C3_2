using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PS07C3
{
    public interface IArticuloView
    {
        void MostrarArticulos(List<Articulo> articulos);
        void MostrarExistencias(List<SucursalStock> existencias);
        void MostrarOfertas(List<Oferta> ofertas);
        void MostrarUnArticulo(Articulo articulo);
        void MostrarInventario(List<SucursalStock> existencias);
        void MostrarOfertasArticulo(List<Oferta> ofertas);
        void LimpiarDetalles();
        void LimpiarFormulario();
    }
}
