using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.html;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidad;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class Ticket_venta : Form
    {
        public Venta venta;

        public Ticket_venta(Venta _venta)
        {
            this.venta = _venta; 
            InitializeComponent();
            this.LoadInit();
        }

        // Permite el despalzamiento del formulario por la pantalla.
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int IParam);

        private void header_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void BCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadInit() 
        {
            this.LoadPInformacionVenta();
            this.LoadPInformacionCliente();
            this.cargarDetalle();
        }

        public void LoadPInformacionVenta()
        {
            // Manejamos los datos.   
            //Nro. Venta. 
            string nro = "#" + this.venta.id_venta.ToString("D10");

            this.LVTicket.Text = nro;
            this.LVDate.Text = this.venta.fecha_venta.ToString();

            this.LVVendedor.Text = this.venta.caja.usuario.empleado.nombreCompleto_empleado;
            this.LVCaja.Text = this.venta.caja.id_caja.ToString();

            this.LVEstado.Text = this.venta.estado_venta == true ? "Activa" : "Cancelada";
        }

        public void LoadPInformacionCliente()
        {
            this.LVCliente.Text = this.venta.cliente.nombreCompleto_cliente;
            this.LVIdentificacion.Text = this.venta.cliente.identificacion_cliente.ToString();

            this.LVTelefono.Text = this.venta.cliente.persona.contactos?.FirstOrDefault().telefono.ToString();
            this.LVDireccion.Text = this.venta.cliente.persona.direcciones?.FirstOrDefault().calle + " " + this.venta.cliente.persona.direcciones?.FirstOrDefault().altura + " (" + this.venta.cliente.persona.direcciones?.FirstOrDefault().cod_postal + ")";
        }

        public object cargarDGV(ICollection<Detalle_venta> _lista)
        {
            var tabla = _lista.Select((detalle, index) => new
            {
                Codigo = detalle.producto.sku_producto,
                Producto = detalle.producto.producto_completo,
                Cantidad = detalle.cantidad_producto,
                PrecioU = detalle.precio_unitario,
                Subtotal = detalle.subtotal,
            }).ToList(); // Convierte el resultado a una lista para que se pueda asignar al DataGridView  

            return tabla;
        }

        public void cargarDetalle()
        {
            this.dataGridView1.DataSource = null;
            this.dataGridView1.Columns.Clear();
            this.dataGridView1.Rows.Clear();

            this.dataGridView1.DataSource = cargarDGV(venta.detalles);

            this.LTotalPedido.Text = "Total: $" + Convert.ToString(this.venta.monto_venta);
        }

        private void BTNDescargar_Click(object sender, EventArgs e)
        {
            if (this.venta == null)
            {
                MessageBox.Show("Hemos tenido un problema, no se pudo descargar el pdf.", "Atencion.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Cargar la plantilla HTML del PDF desde los recursos.
            // En este caso lo cargamos como string aunque tambien podria tratarse como binario.  

            // Path.Combine: Une las partes de la ruta(BaseDirectory, Plantillas, Factura.html) utilizando el separador de directorios correcto del sistema operativo(por ejemplo, \ en Windows o / en Linux / macOS
            // AppDomain.CurrentDomain.BaseDirectory: Obtiene la ruta base del directorio donde se ejecuta la aplicación, útil para encontrar archivos de configuración o plantillas adjuntas.
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plantilla", "Plantilla_ticket_venta.html");

            if (!File.Exists(ruta))
            {
                MessageBox.Show("Plantilla no encontrada: " + ruta);
                return;
            }

            // Si la ruta existe leemos su contenido
            string Texto_Html = File.ReadAllText(ruta);

            // Manejamos los datos.   
            //Nro. Venta. 
            string nro = "#" + this.venta.id_venta.ToString("D10");
            //Estado.

            // Reemplazar los marcadores en el HTML con los datos del proveedor y del pedido
            // Informacion venta
            Texto_Html = Texto_Html.Replace("@NroTicket",nro);
            Texto_Html = Texto_Html.Replace("@FechaHora", this.venta.fecha_venta.ToString());
            Texto_Html = Texto_Html.Replace("@NroCaja", this.venta.id_caja.ToString());
            Texto_Html = Texto_Html.Replace("@Vendedor", this.venta.caja.id_usuario.ToString());
            // Informacion cliente
            Texto_Html = Texto_Html.Replace("@Cliente", this.venta.cliente.nombreCompleto_cliente);
            Texto_Html = Texto_Html.Replace("@Identificacion", this.venta.cliente.identificacion_cliente.ToString());
            Texto_Html = Texto_Html.Replace("@Telefono", this.venta.cliente.persona.contactos.FirstOrDefault().telefono.ToString());

            Direccion direccion = this.venta.cliente.persona.direcciones?.FirstOrDefault();

            Texto_Html = Texto_Html.Replace("@Direccion", direccion?.calle + " " + direccion.altura + " (" + direccion.cod_postal + ")");

            // Construir las filas de la tabla con los productos comprados
            StringBuilder filas = new StringBuilder();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; // Evita leer la fila vacía final si estuviera activa

                string sku = row.Cells["COdigo"].Value?.ToString();
                string producto = row.Cells["Producto"].Value?.ToString();
                string cantidad = row.Cells["Cantidad"].Value?.ToString();
                string precioUnit = row.Cells["PrecioU"].Value?.ToString();
                string subtotal = row.Cells["Subtotal"].Value?.ToString();

                filas.AppendLine("<tr>");
                filas.AppendLine($"  <td colspan='2' style='padding-top: 4px; font-weight: bold;'>[{sku}] {producto?.ToUpper()}</td>");
                filas.AppendLine("</tr>");

                filas.AppendLine("<tr>");
                filas.AppendLine($"  <td style='text-align: left; padding-bottom: 3px; border-bottom: 1px dotted #999999;'>{cantidad} x {precioUnit}</td>");
                filas.AppendLine($"  <td style='text-align: right; padding-bottom: 3px; border-bottom: 1px dotted #999999; font-weight: bold;'>{subtotal}</td>");
                filas.AppendLine("</tr>");
            }

            Texto_Html = Texto_Html.Replace("@FilasProductos", filas.ToString());

            // Reemplazamos el Total.
            Texto_Html = Texto_Html.Replace("@TotalFinal", this.venta.monto_venta.ToString("C"));

            // Mostrar un cuadro de diálogo para seleccionar la ubicación donde guardar el PDF
            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = string.Format("Ticket_Venta{0}.pdf", nro + DateTime.Today.ToString("ddMMyyyy"));
            savefile.Filter = "Pdf Files | *.pdf";

            // Si el usuario confirma la descarga
            if (savefile.ShowDialog() == DialogResult.OK)
            {
                // Flujo de creacion del archivo.
                /*
                    1. Se crea archivo físico vacío
                    2. Se crea estructura PDF en memoria
                    3. Se conecta estructura con archivo
                    4. Se abre el documento
                    5. Se lee el HTML
                    6. Se traduce HTML → objetos PDF
                    7. Se escriben esos objetos en el archivo
                    8. Se cierra el documento
                    9. Se libera el archivo
                */
            
                using (FileStream stream = new FileStream(savefile.FileName, FileMode.Create))
                {
                    iTextSharp.text.Rectangle tamanoTicket = new iTextSharp.text.Rectangle(226, 650);

                    Document pdfDoc = new Document(tamanoTicket, 10, 10, 10, 10);

                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);

                    pdfDoc.Open();

                    // Leer el HTML y agregarlo al documento PDF
                    using (StringReader sr = new StringReader(Texto_Html))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                    }
                    // Cerrar el documento y el stream
                    pdfDoc.Close();

                    MessageBox.Show("La descarga se llevo a cabo correctamente.", "Descarga Finalizada.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
