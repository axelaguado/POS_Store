using iTextSharp.tool.xml.css;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidad;
using WindowsFormsApp1.CapaNegocio;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class Descuento : Form
    {
        public event Action<Detalle_venta> OnItemAgregado;

        private bool load_CBProducto;
        private bool load_ErrorProvider;

        private Producto producto_seleccionado;
        private CancellationTokenSource cts;

        public Descuento()
        {
            InitializeComponent();
            this.cts = new CancellationTokenSource();
        }

        public void LimpiarForm() 
        {
            producto_seleccionado = null;

            this.CBProducto.SelectedIndex = -1;
            this.CBProducto.Text = string.Empty;

            this.LVPrecioCosto.Text = "-";
            this.LVPrecioVentaActual.Text = "-";

            this.LVDescuento.Text = "-";
        }

        private async void CBProdoucto_TextChanged(object sender, EventArgs e)
        {
            // Si se esta cargando el combobox no ejecuto el evento.
            if (this.load_CBProducto)
            {
                return;
            }

            cts.Cancel(); // Cancela la consulta anterior si aún está en proceso
            cts = new CancellationTokenSource(); // Crea un nuevo token de cancelación
            var token = cts.Token;

            string text = this.CBProducto.Text;

            CN_Producto producto = new CN_Producto();

            try
            {
                if (!string.IsNullOrWhiteSpace(this.CBProducto.Text))
                {
                    this.CargarCBProducto(await producto.Get_ProductosActivosAsync(token, text), text);
                }
                else
                {
                    this.LoadCBProducto();
                    this.LVPrecioCosto.Text = "-";
                    this.LVPrecioVentaActual.Text = "-";
                    this.LVDescuento.Text = "-";
                }
            }
            catch (Exception) when (token.IsCancellationRequested)
            {
                // Atrapa TaskCanceledException, EntityCommandExecutionException, SqlException...
                // CUALQUIER error que haya ocurrido porque ESTE token específico fue cancelado.
            }
            catch (Exception ex)
            {
                List<Producto> lista = new List<Producto>();
                Producto errorproducto = new Producto();

                errorproducto.nombre_producto = "Ha ocurrido un error, vuelva a intentarlo.";
                errorproducto.id_producto = 0;

                lista.Add(errorproducto);

                this.load_CBProducto = true;
                this.CBProducto.DataSource = lista;
            }
            finally
            {
                this.load_CBProducto = false;
            }
        }

        private void CBProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Si se esta cargando el combobox no ejecuto el evento.
            if (this.load_CBProducto)
            {
                return;
            }

            if (this.CBProducto.SelectedIndex == -1 && Convert.ToInt32(this.CBProducto.SelectedValue) < 1)
            {
                return;
            }

            this.producto_seleccionado = this.CBProducto.SelectedItem as Producto;

            this.LVPrecioCosto.Text = this.producto_seleccionado != null? $"${this.producto_seleccionado.precio_costo}" : "-";
            this.LVPrecioVentaActual.Text = this.producto_seleccionado != null ? $"${this.producto_seleccionado.precio_venta}" : "-";

            this.CalcularDescuentoFinal();
        }

        public void CargarCBProducto(List<Producto> _lista, string text)
        {
            this.CBProducto.DropDownStyle = ComboBoxStyle.DropDown;

            this.CBProducto.ValueMember = "id_producto";
            this.CBProducto.DisplayMember = "producto_completo";

            // Cuando escribo algo se muestar la lista
            if (_lista.Count > 0)
            {
                /*
                    Internamente pasa esto:

                    1. cambia DataSource
                    2. cambia Text
                    3. dispara TextChanged OTRA VEZ
                 */

                this.load_CBProducto = true;
                this.CBProducto.DataSource = _lista;
                this.CBProducto.SelectedIndex = -1;
                this.CBProducto.Text = text;
                this.CBProducto.SelectionStart = text.Length;
            }
            else
            {
                List<Producto> lista = new List<Producto>();
                Producto sinproducto = new Producto();

                sinproducto.nombre_producto = "No se encontraron elementos";
                sinproducto.id_producto = 0;

                if (this.producto_seleccionado == null)
                {
                    lista.Add(sinproducto);
                    this.load_CBProducto = true;
                    this.CBProducto.DataSource = lista;
                    this.CBProducto.SelectedIndex = -1;
                    this.CBProducto.Text = text;
                    this.CBProducto.SelectionStart = text.Length;
                }
                else
                {
                    lista.Add(producto_seleccionado);
                    this.load_CBProducto = true;
                    this.CBProducto.DataSource = lista;
                    this.CBProducto.SelectionStart = producto_seleccionado.producto_completo.Length;
                }
            }
        }

        public void LoadCBProducto()
        {
            CN_Producto producto = new CN_Producto();
            List<Producto> lista_producto = producto.Get_Productos();

            this.CBProducto.ValueMember = "id_producto";
            this.CBProducto.DisplayMember = "producto_completo";

            this.load_CBProducto = true;
            this.CBProducto.DataSource = lista_producto;
            this.CBProducto.SelectedIndex = -1;
            this.load_CBProducto = false;
        }

        public void CalcularDescuentoFinal() 
        {
            this.load_ErrorProvider = false; 

            this.ValidateChildren();

            if (producto_seleccionado != null && this.load_ErrorProvider == false)
            {
                int.TryParse(this.TBCantidad.Text, out int cantidad);
                decimal.TryParse(this.TBPrecioVenta.Text, out decimal precio_venta_nuevo);

                decimal sin_descuento = cantidad * this.producto_seleccionado.precio_venta;

                decimal diferencia = sin_descuento - precio_venta_nuevo;

                this.LVDescuento.Text = decimal.Round(diferencia, 2).ToString();

                if (diferencia < 0)
                {
                    this.LVDescuento.ForeColor = Color.Red;
                }
                else
                {
                    this.LVDescuento.ForeColor = Color.LimeGreen;
                }
            }
            else 
            {
                this.LVDescuento.Text = "-";
                this.LVDescuento.ForeColor = Color.White;
            }
        }

        // ----- Eventos de validacion
        private void TBPrecioVenta_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.TBPrecioVenta.Text))
            {
                this.errorProvider1.SetError(this.TBPrecioVenta, "Debe ingresar un precio de venta.");
                this.load_ErrorProvider = true;
            }
            else if (!decimal.TryParse(this.TBCantidad.Text, out decimal precio))
            {
                this.errorProvider1.SetError(this.TBPrecioVenta, "El campo Precio Venta debe ser un valor numerico.");
                this.load_ErrorProvider = true;
            }
            else if (precio <= 0)
            {
                this.errorProvider1.SetError(this.TBPrecioVenta, "El campo Precio Venta deber ser mayor a cero.");
                this.load_ErrorProvider = true;
            }
            else if (decimal.Round(precio, 2) != precio) 
            {
                this.errorProvider1.SetError(this.TBPrecioVenta, "El campo Precio Venta permite hasta dos decimales.");
                this.load_ErrorProvider = true;
            }
            else
            {
                this.errorProvider1.SetError(this.TBPrecioVenta, "");
            }

        }

        private void TBCantidad_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(this.TBCantidad.Text))
            {
                this.errorProvider1.SetError(this.TBCantidad, "Debe ingresar una cantidad.");
                this.load_ErrorProvider = true;
            }
            else if (!int.TryParse(this.TBCantidad.Text, out int cantidad))
            {
                this.errorProvider1.SetError(this.TBCantidad, "El campo Cantidad debe ser un valor numerico entero.");
                this.load_ErrorProvider = true;
            }
            else if (cantidad <= 0)
            {
                this.errorProvider1.SetError(this.TBCantidad, "El campo Cantidad deber ser mayor a cero.");
                this.load_ErrorProvider = true;
            }
            else
            {
                this.errorProvider1.SetError(this.TBCantidad, "");
            }
        }

        // ----- Otros eventos
        private void TB_TextChanged(object sender, EventArgs e)
        {
            // Convierte el objeto sender en un TextBox.
            System.Windows.Forms.TextBox textBox = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrEmpty(textBox.Text))
            {

                if (textBox.Text.Contains("."))
                {
                    string modificado = textBox.Text.Replace(".", ",");
                    textBox.Text = modificado;

                    // Mover el cursor al final del texto.
                    textBox.SelectionStart = textBox.Text.Length;
                }
            }

            this.CalcularDescuentoFinal();

        }

        private void BTNAgregar_Click(object sender, EventArgs e)
        {
            decimal.TryParse(this.TBPrecioVenta.Text, out decimal precio_venta);
            int.TryParse(this.TBCantidad.Text, out int cantidad);

            try
            {   
                Detalle_venta item = new Detalle_venta
                {
                    id_producto = this.producto_seleccionado.id_producto,
                    cantidad_producto = cantidad,
                    precio_costo = this.producto_seleccionado.precio_costo,
                    precio_unitario = precio_venta / cantidad,
                    subtotal = precio_venta,
                };

                this.OnItemAgregado?.Invoke(item); // Lo manda directo al carrito sin cerrar la ventana
                MessageBox.Show($"El producto con descuento se agrego al carrito.", "Confirmacion.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LimpiarForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTNVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TBCantidad_TextChanged(object sender, EventArgs e)
        {
            this.CalcularDescuentoFinal();
        }
    }
}
