using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.CapaEntidad
{
    public class Session
    {
        // Esta única línea te da acceso global desde cualquier formulario o capa
        public static Session actual { get; private set; }

        public int id_user { get; set; }

        public string nombre { get; set; }

        public string apellido { get; set; }

        public string username { get; set; }

        public string tipo_perfil { get; set; }

        // Propiedad extra útil para mostrar en el menú o tickets
        public string NombreCompleto => $"{apellido}, {nombre}";

        // Método para iniciar sesión desde tu Login
        public static void Iniciar(Session nuevaSesion)
        {
            actual = nuevaSesion;
        }

        // Método para limpiar todo al cerrar sesión
        public static void Cerrar()
        {
            actual = null;
        }
    }
}
