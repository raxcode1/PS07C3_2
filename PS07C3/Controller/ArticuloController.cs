using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3.Controller
{
    public class ArticuloController
    {
        private readonly IArticuloView _view;
        private readonly ArticuloRepository _repositorio;

        public ArticuloController(IArticuloView view)
        {
            _view = view;
            _repositorio = new ArticuloRepository();
        }

        public void EjecutarBusqueda(string buscar)
        {
            // Buscar los articulos principales
            List<Articulo> articulos = _repositorio.BuscarTodos(buscar);
            _view.MostrarArticulos(articulos);

            // Si hay resultados, buscar dependencias usando el primer elemento
            if (articulos.Count > 0)
            {
                string primerArticuloId = articulos[0].IdProducto;
                CargarDetallesArticulo(primerArticuloId);
            }
            else
            {
                _view.LimpiarDetalles();
            }
        }

        public void CargarDetallesArticulo(string articuloId)
        {
            List<SucursalStock> existencias = _repositorio.ObtenerExistencias(articuloId);
            List<Oferta> ofertas = _repositorio.ObtenerOfertas(articuloId);

            _view.MostrarExistencias(existencias);
            _view.MostrarOfertas(ofertas);
        }

        public bool BuscarUnArticulo(string articuloId)
        {
            // Buscamos el articulo individual desde el repositorio
            Articulo articulo = _repositorio.ObtenerUnArticulo(articuloId);

            // Si se encuentra, se manda directamente a la vista
            if (articulo != null)
            {
                _view.MostrarUnArticulo(articulo);
                CargarDetallesArticulo(articuloId);
                return true;
            }
            else
            {
                _view.LimpiarFormulario();
                _view.LimpiarDetalles();
                return false;
            }
        }
    }
}
