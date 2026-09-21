using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    internal class LoginModel
    {
        public string Clave { get; set; }
        public string Sucursal { get; set; }
        public string Users { get; set; }
        public string Nombre { get; set; }

    }

    internal class InfoCiaModel
    {
        public string Rnc { get; set; }
        public string Cianombre { get; set; }
        public string Direction { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string ClienteContado { get; set; }
    }

    internal class LoginManager
    {
        private string password;

        private void getUser(string usuario)
        {
            // Instanciamos el controlador pasandole la cadena de conexion
            LoginController loginController = new LoginController(cnn.db);

            LoginModel _usuario = loginController.GetUser(usuario);
            // Obtiene y asigna usuario, busca el registro del usuario

            if (_usuario != null)
            { // asigna la data obtenida de la tabla a las variables
              // publicas
                password = _usuario.Clave;
                cnn.miSucursal = _usuario.Sucursal;
                cnn.miUsuario = _usuario.Users;
                cnn.miNombre = _usuario.Nombre;

                // Obtiene y asigna la informacion de la compañia
                InfoCiaModel infoEmpresa = loginController.BuscarInfoCia();
                if (infoEmpresa != null)
                {
                    cnn.miRnc = infoEmpresa.Rnc;
                    cnn.miRNCnombre = infoEmpresa.Cianombre;
                    cnn.miDireccion = infoEmpresa.Direction;
                    cnn.miCorreo = infoEmpresa.Correo;
                    cnn.miTelefono = infoEmpresa.Telefono;
                    cnn.miCteContado = infoEmpresa.ClienteContado;
                }
            }
        }
    }
}