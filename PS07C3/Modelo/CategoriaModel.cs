using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class CategoriaModel
    {
        public int CategoriaID { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
        public int Activo { get; set; }
    }

    public class CategoriaSubModel
    {
        public int ID { get; set; }
        public string IDCATEGORIA { get; set; }
        public string SUBCATEGORIA { get; set; }
        public string NOMBRE { get; set; }
        public int? ESTATUS { get; set; }

    }
}