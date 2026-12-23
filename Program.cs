using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using WindowsFormsApp1.CapaNegocio;
using WindowsFormsApp1.CapaPresentacion;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
 
            try
            {
                CN_BackUp cn_backup = new CN_BackUp(); // Tu clase de negocio

                // 1. Chequeamos si la BD ya existe en esta PC
                if (!cn_backup.ExisteDB())
                {
                    // Buscamos la plantilla al lado del ejecutable (.exe)
                    string rutaPlantilla = Path.Combine(Application.StartupPath, "Plantilla", "BackUp_Init.bak");

                    if (File.Exists(rutaPlantilla))
                    {
                        // Reutilizamos Restore() que ya crea y reubica todo solo
                        cn_backup.RestoreConPermisos(rutaPlantilla);
                        MessageBox.Show("Base de datos inicial configurada correctamente.", "Instalación Inicial.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la base de datos ni el archivo BackUp_Init.bak para crearla.", "Error de Inicio.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 2. Arranca el sistema normal
                Application.Run(new Inicio());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar o inicializar la base de datos:\n{ex.Message}  {ex.InnerException}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }
    }
}
