using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3.Controller
{
    public class ArticuloController
    {
        private readonly ArticuloRepository _repository;
        private readonly IArticuloView _view;

        public ArticuloController(IArticuloView view)
        {
            _view = view;
            _repository = new ArticuloRepository();
        }

        public void EjecutarBusqueda(string buscar)
        {
            // Buscar los articulos principales
            List<Articulo> articulos = _repository.BuscarTodos(buscar);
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

        private void CargarDetallesArticulo(string id)
        {
            var existencias = _repository.ObtenerExistencias(id);
            var ofertas = _repository.ObtenerOfertas(id);

            _view.MostrarExistencias(existencias);
            _view.MostrarOfertas(ofertas);
        }
    }
}
