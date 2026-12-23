using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidad;
using WindowsFormsApp1.CapaNegocio;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class VerificarUsuario : Form
    {
        public bool load_errorProviderIngresoAutorizado;

        public VerificarUsuario()
        {
            InitializeComponent();
        }

        private void BTNCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Evento para accesos autorizados 
        private void BTNIngresar_Click(object sender, EventArgs e)
        {
            this.load_errorProviderIngresoAutorizado = false;

            this.ValidateChildren();

            if (this.load_errorProviderIngresoAutorizado)
            {
                return;
            }

            string username = this.TBUsername.Text;
            string contraseña = this.TBPassword.Text;

            CN_Usuario usuario = new CN_Usuario();

            try
            {
                Usuario autorizado = usuario.loginUsuario(username, contraseña);

                if (autorizado != null && (autorizado.tipo_usuario.descripcion_tipo.Equals("Administrador") || autorizado.tipo_usuario.descripcion_tipo.Equals("Gerente")))
                {
                    MessageBox.Show("Cuenta autorizada.", "Autorizado.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("La cuenta ingresada no se encuentra autarizada.", "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                }

            }
            catch (UnauthorizedAccessException na)
            {
                MessageBox.Show("Error: " + na.Message, "Datos no validos.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message);
                // MessageBox.Show($"Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        // ------ Validaciones

        private void TBUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.TBUsername.Text))
            {
                this.errorProvider1.SetError(this.TBUsername, "Debe ingresar el nombre de usuario de la cuenta autorizada.");
                this.load_errorProviderIngresoAutorizado = true;
            }
            else
            {
                this.errorProvider1.SetError(this.TBUsername, "");
            }
        }

        private void TBPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.TBPassword.Text))
            {
                this.errorProvider1.SetError(this.TBPassword, "Debe ingresar la contraseña de la cuenta autorizada.");
                this.load_errorProviderIngresoAutorizado = true;
            }
            else
            {
                this.errorProvider1.SetError(this.TBPassword, "");
            }
        }
    }
}
