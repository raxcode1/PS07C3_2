using PS07C3;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class ArticuloController
    {
        private readonly ArticuloRepositorio _repositorio;
        private readonly IArticuloView _view;

        public ArticuloController(IArticuloView view)
        {
            _view = view;
            _repositorio = new ArticuloRepositorio(cnn.db);
        }

        public void EjecutarBusqueda(string buscar)
        {
            // Buscar los artículos principales
            List<ArticuloModel> articulos = _repositorio.BuscarTodos(buscar);
            _view.MostrarArticulos(articulos);

            // Si hay resultados, buscar dependencias usando el primer elemento
            if (articulos.Count > 0)
            {
                string primerArticuloId = articulos[0].IdProducto;
                Muestra_Detalles_De_Un_Articulo(primerArticuloId);
            }
            else
            {
                _view.LimpiarDetalles();
            }
        }

        public bool BuscarUnArticulo(string articuloId)
        {
            // Buscamos el articulo individual desde el repositorio
            ArticuloModel articulo = _repositorio.ObtenerUnArticulo(articuloId);

            // Si se encuentra, se manda directamente a la vista
            if (articulo != null)
            {
                _view.MostrarUnArticulo(articulo);
                Muestra_Detalles_De_Un_Articulo(articuloId);
                return true;
            }
            else
            {
                _view.LimpiarFormulario();
                _view.LimpiarDetalles();
                return false;
            }
        }

        public void Muestra_Detalles_De_Un_Articulo(string articuloId)
        {
            List<SucursalStockModel> existencias = _repositorio.ConsultaInventario(articuloId);
            List<OfertaModel> ofertas = _repositorio.ConsultaOferta(articuloId);

            _view.MostrarInventario(existencias);
            _view.MostrarOfertasArticulo(ofertas);
        }

        // ================================================
        // REALIZA REGISTRO EN TABLA (Insert/Update/Delete)
        // ------------------------------------------------
        public void RegistrarArticulo(ArticuloModel articulo)
        {
            // Aquí puedes agregar validaciones de negocio antes de guardar
            if (string.IsNullOrEmpty(articulo.IdProducto))
                throw new Exception("El ID del producto no puede estar vacío.");

            _repositorio.Insertar(articulo);
        }

        public void ModificarArticulo(ArticuloModel articulo)
        {
            _repositorio.Actualizar(articulo);
        }

        public void DarDeBajaArticulo(string idProducto)
        {
            if (string.IsNullOrEmpty(idProducto)) return;
            _repositorio.Borrar(idProducto);
        }


        public void ProcesarGuardado(string articulo, List<SucursalStockModel> listaStock)
        {
            // El controlador valida o coordina la acción
            _repositorio.GuardarStock(listaStock);
        }
    }
}

