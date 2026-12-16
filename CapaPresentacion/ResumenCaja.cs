using iTextSharp.text.pdf.codec.wmf;
using Org.BouncyCastle.Crypto.Modes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidad;
using WindowsFormsApp1.CapaNegocio;
using static iTextSharp.tool.xml.html.HTML;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class ResumenCaja : Form
    {
        public Caja cajaResumen;
        public GestionVentas gestion_ventas;
        public GestionCajas gestion_cajas;
        public event Action OnVolver;

        public ResumenCaja(int id_caja, GestionVentas _formulario)
        {
            InitializeComponent();
            this.cajaResumen = this.GetCajaResumen(id_caja);
            this.gestion_ventas = _formulario;
            this.LoadInit();
        }

        public ResumenCaja(int id_caja, GestionCajas _formulario)
        {
            InitializeComponent();
            this.cajaResumen = this.GetCajaResumen(id_caja);
            this.gestion_cajas = _formulario;
            this.LoadInit();
        }

        public void LoadInit()
        {
            this.LoadPInfoGeneral();
            this.LoadPVentas();
            this.LoadPMovimientos();
            this.LoadPPagos();
            this.LoadPTopProductos();
        }

        public Caja GetCajaResumen(int id_caja)
        {
            CN_Caja caja = new CN_Caja();

            try
            {
                Caja encontrada = caja.ObtenerCaja(id_caja);

                if (encontrada != null)
                {
                    return encontrada;
                }

                return null;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Atencion.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        // Cargamos la info inicial en los distintos paneles.
        public void LoadPInfoGeneral()
        {
            this.LVUsuario.Text = this.cajaResumen.usuario.username;
            this.LVCaja.Text = this.cajaResumen.id_caja.ToString();
            this.LVApertura.Text = this.cajaResumen.fecha_apertura.ToString();
            TimeSpan transcurrido = DateTime.Now.Subtract(this.cajaResumen.fecha_apertura);
            string transcurridoHoras = transcurrido.Hours + "hs:" + transcurrido.Minutes + "min:" + transcurrido.Seconds + "sec";
            this.LVTiempo.Text = transcurrido.Days != 0 ? transcurrido.Days + " dias - " + transcurridoHoras : transcurridoHoras;
            this.LVEstado.Text = this.cajaResumen.estado_caja == true ? "Abierta." : "Cerrada.";
        }

        public void LoadPVentas()
        {
            this.SetUpDGVVentas();

            int tickets_activos = this.cajaResumen.ventas.Where(v => v.estado_venta == true).Count();
            int tickets_cancelados = this.cajaResumen.ventas.Where(v => v.estado_venta == false).Count();
            decimal total_activas = this.cajaResumen.ventas.Where(v => v.estado_venta == true).Sum(v => v.monto_venta);
            decimal total_cancelados = this.cajaResumen.ventas.Where(v => v.estado_venta == false).Sum(v => v.monto_venta);

            this.LVTicketCancelados.Text = $"${total_cancelados} ({tickets_cancelados})";
            this.LVTicketsActivos.Text = $"${total_activas} ({tickets_activos})";
        }

        public void LoadPMovimientos()
        {
            this.SetUpDGVMovimientos();

            decimal ingresos = this.cajaResumen.movimientos.Where(m => m.tipo_movimiento.descripcion_tipo == "Ingreso" && m.estado_movimiento == true).Sum(m => m.monto_movimiento);
            decimal egresos = this.cajaResumen.movimientos.Where(m => m.tipo_movimiento.descripcion_tipo == "Egreso" && m.estado_movimiento == true).Sum(m => m.monto_movimiento);

            this.LVIngresos.Text = "$ " + ingresos;
            this.LVEgresos.Text = "$ " + egresos;
        }

        public void LoadPPagos()
        {
            this.SetUpDGVPagos();

            // Metodos
            List<Pago> pagos = this.cajaResumen.ventas
                                      .SelectMany(v => v.pagos)
                                      .Where(p => p.estado_pago == true)
                                      .ToList();

            // List<Movimiento_caja> vueltos = this.cajaResumen.movimientos.Where(m => m.descripcion_movimiento.Contains("Vuelto") && m.estado_movimiento == true).ToList(); //.Sum(m => m.monto_movimiento);
            List<Pago> pagos_efectivo = pagos.Where(p => p.metodo.descripcion_metodo == "Efectivo").ToList();

            decimal pagos_totalEfectivo = pagos_efectivo.Sum(p => p.importe_pago);
           // decimal vueltos_total = vueltos.Sum(v => v.monto_movimiento);

            this.LVEfectivo.Text = "$" + decimal.Round(pagos_totalEfectivo, 2);
            this.LVTransferencia.Text = "$" + pagos.Where(p => p.metodo.descripcion_metodo == "Transferencia").Sum(p => p.importe_pago);
            this.LVDebito.Text = "$" + pagos.Where(p => p.metodo.descripcion_metodo == "Debito").Sum(p => p.importe_pago);
            this.LVCredito.Text = "$" + pagos.Where(p => p.metodo.descripcion_metodo == "Credito").Sum(p => p.importe_pago);
            this.LVOtros.Text = "$" + pagos.Where(p => p.metodo.id_metodo > 4).Sum(p => p.importe_pago);

        }

        public void LoadPTopProductos()
        {
            // 1. Agrupamos y obtenemos los más vendidos ordenados de MAYOR a MENOR
            var detalles = this.cajaResumen.ventas
                                    .SelectMany(v => v.detalles)
                                    .GroupBy(d => d.id_producto)
                                    .Select(g => new
                                    {
                                        // Tomamos el nombre del primer detalle del grupo
                                        NombreProducto = g.FirstOrDefault()?.producto?.producto_completo ?? "Desconocido",
                                        Cantidad = g.Sum(d => d.cantidad_producto)
                                    })
                                    .OrderByDescending(g => g.Cantidad) // De mayor a menor para el Top
                                    .ToList();

            int indice = 0;

            // Recorremos las 5 posiciones
            foreach (var detalle in detalles)
            {
                indice = indice + 1;

                if (indice > 5) return;

                string nombreControl = "LVTop" + indice;

                Control[] controlEncontrado = this.Controls.Find(nombreControl, true);

                if (controlEncontrado != null)
                {
                    controlEncontrado[0].Text = detalle.NombreProducto + " (" + detalle.Cantidad + "u.)";
                }

            }
        }

        // Cargamoms las tablas.
        public object LoadVentas(List<Venta> _ventas)
        {
            var tabla = _ventas.Select((venta, index) => new
            {
                NroVenta = venta.id_venta,
                Fecha = venta.fecha_venta.Day + "/" + venta.fecha_venta.Month + " - " + venta.fecha_venta.ToShortTimeString(),
                Cliente = venta.cliente.nombreCompleto_cliente,
                Productos = venta.detalles.Count,
                Total = "$ " + venta.monto_venta,
                Estado = venta.estado_venta
            }
            ).ToList();

            return tabla;
        }

        public object LoadMovimientos(List<Movimiento_caja> _movimientos)
        {
            var tabla = _movimientos.Select((movimiento, index) => new
            {
                NroMovimiento = movimiento.id_movimiento,
                Fecha = movimiento.fecha_movimiento.Day + "/" + movimiento.fecha_movimiento.Month + " - " + movimiento.fecha_movimiento.ToShortTimeString(),
                Tipo = movimiento.tipo_movimiento.descripcion_tipo,
                Descripcion = movimiento.descripcion_movimiento,
                Monto = "$ " + movimiento.monto_movimiento,
                Estado = movimiento.estado_movimiento
            }
            ).ToList();

            return tabla;
        }

        public object LoadPagos(List<Pago> _pagos)
        {
            var tabla = _pagos.Select((pago, index) => new
            {
                NroPago = pago.id_pago,
                NroVenta = pago.id_venta.ToString(),
                Fecha = pago.fecha_pago.Day + "/" + pago.fecha_pago.Month + " - " + pago.fecha_pago.ToShortTimeString(),
                Metodo_pago = pago.metodo.descripcion_metodo,
                Importe = "$ " + pago.importe_pago,
                Estado = pago.estado_pago
            }
           ).ToList();

            return tabla;
        }

        // Configuramos las tablas
        public void SetUpDGVVentas()
        {
            this.DGVVentas.DataSource = null;
            this.DGVVentas.Columns.Clear();
            this.DGVVentas.Rows.Clear();

            this.DGVVentas.DataSource = LoadVentas(this.cajaResumen.ventas.OrderBy(v => v.fecha_venta).ToList());

            this.DGVVentas.Columns["Estado"].Visible = false;

            DataGridViewButtonColumn btnColumnTicket = new DataGridViewButtonColumn();
            btnColumnTicket.Name = "CTicket";
            btnColumnTicket.HeaderText = "Ticket";
            btnColumnTicket.Text = "Ver Ticket";
            btnColumnTicket.UseColumnTextForButtonValue = true;
            btnColumnTicket.FlatStyle = FlatStyle.Standard;
            this.DGVVentas.Columns.Add(btnColumnTicket);
            this.DGVVentas.Columns["CTicket"].HeaderCell.Style.BackColor = Color.LightGreen;
            this.DGVVentas.Columns["CTicket"].HeaderCell.Style.SelectionBackColor = Color.LightGreen;

            this.AddColumnState(this.DGVVentas);
        }

        public void SetUpDGVMovimientos()
        {
            this.DGVMovimientos.DataSource = null;
            this.DGVMovimientos.Columns.Clear();
            this.DGVMovimientos.Rows.Clear();

            this.DGVMovimientos.DataSource = LoadMovimientos(this.cajaResumen.movimientos.OrderBy(m => m.fecha_movimiento).ToList());

            this.DGVMovimientos.Columns["Estado"].Visible = false;

            this.AddColumnState(this.DGVMovimientos);
        }

        public void SetUpDGVPagos()
        {
            this.DGVPagos.DataSource = null;
            this.DGVPagos.Columns.Clear();
            this.DGVPagos.Rows.Clear();

            List<Pago> pagos = this.cajaResumen.ventas
                                      .SelectMany(v => v.pagos)
                                      .ToList();

            this.DGVPagos.DataSource = LoadPagos(pagos);

            this.DGVPagos.Columns["Estado"].Visible = false;
        }

        public void AddColumnState(DataGridView sender)
        {
            DataGridViewButtonColumn btnColumnState = new DataGridViewButtonColumn();
            btnColumnState.Name = "CEstado";
            btnColumnState.HeaderText = "Estado";
            btnColumnState.UseColumnTextForButtonValue = false;
            btnColumnState.FlatStyle = FlatStyle.Standard;
            sender.Columns.Add(btnColumnState);
            sender.Columns["CEstado"].HeaderCell.Style.BackColor = Color.LightGray;
            sender.Columns["CEstado"].HeaderCell.Style.SelectionBackColor = Color.LightGray;
        }


        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            string descripcion = string.Empty;

            if (dgv == null || e.RowIndex < 0) return;

            bool estado = Convert.ToBoolean(dgv.Rows[e.RowIndex].Cells["Estado"].Value);

            if (dgv.Columns.Contains("Descripcion"))
            {
                descripcion = dgv.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString(); 
            }

            // e.Value bajo el evento formatting toma el valor de cada columna en el dgv, con el if le indicamos entonces que e.Value para tal columna tome cierto valor.
            if (dgv.Columns[e.ColumnIndex].Name == "CEstado")
            {
                e.Value = estado? "Cancelar" : "Cancelado";
               
                if (!string.IsNullOrEmpty(descripcion) && descripcion.Contains("Vuelto"))
                {
                    e.Value = estado? "Vinculado" : "Cancelado";
                }
            }

            if (estado)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.PaleTurquoise;
                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            else 
            {
                // Pintamos toda la fila en rojo suave con letra oscura
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.LightCoral;
                dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        // Extras
        private void BTNVolver_MouseEnter(object sender, EventArgs e)
        {
            this.BTVolver.ForeColor = Color.Black;
        }

        private void BTNVolver_MouseLeave(object sender, EventArgs e)
        {
            this.BTVolver.ForeColor = Color.Cyan;
        }

        private void BTNVolver_Click(object sender, EventArgs e)
        {
            if (this.gestion_ventas != null)
            {
                this.BTVolver.ForeColor = Color.Cyan;
                this.gestion_ventas.principal.AbrirFormHijo(this.gestion_ventas);
            }

            if (this.gestion_cajas != null)
            {
                this.BTVolver.ForeColor = Color.Cyan;
                // Aca estamos suscriptos desde el formulario desde el cual se abrio al ResumenCaja
                OnVolver?.Invoke();
            }

        }

        private async void DGVVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgt = sender as DataGridView;

            CN_Venta venta = new CN_Venta();

            // Evitar clics en el encabezado
            if (e.RowIndex < 0) return;

            // Obtener el nombre de la columna clickeada
            string nombreColumna = dgt.Columns[e.ColumnIndex].Name;

            // Obtener el índice de la fila seleccionada
            int filaIndex = e.RowIndex;

            if (nombreColumna == "CTicket")
            {
                try
                {
                    int id_venta = Convert.ToInt32(dgt.Rows[e.RowIndex].Cells["NroVenta"].Value);
                    Venta encontrado = venta.ObtenerVenta(id_venta);

                    if (encontrado != null)
                    {
                        Ticket_venta ticket = new Ticket_venta(encontrado);
                        ticket.Show();
                    }
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Error de validación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            if (nombreColumna == "CEstado")
            {
                bool estado_actual = Convert.ToBoolean(dgt.Rows[filaIndex].Cells["Estado"].Value);

                if (!estado_actual) return;

                if (Session.actual.tipo_perfil.Equals("Empleado"))
                {
                    Form formBG = this.DisplayFormBackGround();

                    VerificarUsuario frm = this.DisplayFormVerificarUsuario();

                    formBG.Show();

                    frm.Owner = formBG;

                    DialogResult resultado = frm.ShowDialog();

                    if (resultado == DialogResult.Cancel)
                    {
                        formBG.Dispose();
                        return;
                    }
                }

                DialogResult confirmacionActivar = MessageBox.Show(
                    "¿Seguro que deseas cancelar esta venta?",
                    "Confirmación.",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmacionActivar == DialogResult.Yes)
                {
                    try
                    {
                        int id_venta = Convert.ToInt32(dgt.Rows[e.RowIndex].Cells["NroVenta"].Value);
                        // Cuando trameos la venta, tambien traemos la entidades asociadas, como los pagos
                        Venta encontrado = venta.ObtenerVenta(id_venta);

                        if (encontrado != null)
                        {
                            int confirmacion = await venta.CancelarVenta(encontrado);

                            if (confirmacion > 0)
                            {
                                MessageBox.Show("La venta fue cancelada correctamente.", "Confirmado.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.cajaResumen = this.GetCajaResumen(this.cajaResumen.id_caja);
                                this.LoadInit();
                            }
                            else
                            {
                                MessageBox.Show("Ha ocurrido un error inesperado, la venta no pudo ser cancelada.");
                            }
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show($"Error de validación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void DGVMovimientos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgt = sender as DataGridView;

            CN_MovimientoCaja movimiento = new CN_MovimientoCaja();

            // Evitar clics en el encabezado
            if (e.RowIndex < 0) return;

            // Obtener el nombre de la columna clickeada
            string nombreColumna = dgt.Columns[e.ColumnIndex].Name;

            // Obtener el índice de la fila seleccionada
            int filaIndex = e.RowIndex;

            if (nombreColumna == "CEstado")
            {
                bool estado_actual = Convert.ToBoolean(dgt.Rows[filaIndex].Cells["Estado"].Value);
                string descripcion_movieminto = Convert.ToString(dgt.Rows[filaIndex].Cells["Descripcion"].Value);

                if (!estado_actual) return;

                if (descripcion_movieminto.Contains("Vuelto")) return; 

                if (Session.actual.tipo_perfil.Equals("Empleado")) 
                {
                    Form formBG = this.DisplayFormBackGround();

                    VerificarUsuario frm = this.DisplayFormVerificarUsuario();

                    formBG.Show();

                    frm.Owner = formBG;

                    DialogResult resultado = frm.ShowDialog();

                    if (resultado == DialogResult.Cancel)
                    {
                        formBG.Dispose();
                        return;
                    }
                }

                DialogResult confirmacionActivar = MessageBox.Show(
                    "¿Seguro que deseas cancelar este movimiento?",
                    "Confirmación.",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmacionActivar == DialogResult.Yes)
                {
                    try
                    {
                        int id_movimiento = Convert.ToInt32(dgt.Rows[e.RowIndex].Cells["NroMovimiento"].Value);
                        // Cuando trameos la venta, tambien traemos la entidades asociadas, como los pagos
                        Movimiento_caja encontrado = movimiento.Obtener_movimiento(id_movimiento);

                        if (encontrado != null)
                        {
                            encontrado.estado_movimiento = false;
                            int confirmacion = movimiento.Actualizar_movimiento(encontrado);

                            if (confirmacion > 0)
                            {
                                MessageBox.Show("El movimiento fue cancelada correctamente.", "Confirmado.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.cajaResumen = this.GetCajaResumen(this.cajaResumen.id_caja);
                                this.LoadInit();
                            }
                            else
                            {
                                MessageBox.Show("Ha ocurrido un error inesperado, el movimiento no pudo ser cancelado.");
                            }
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show($"Error de validación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        public Rectangle GetAreaPContenido()
        {
            Rectangle area = this.RectangleToScreen(this.ClientRectangle);
            return area;
        }

        public Form DisplayFormBackGround()
        {
            Rectangle area = this.GetAreaPContenido();

            Form formBG = new Form();

            formBG.StartPosition = FormStartPosition.Manual;
            formBG.FormBorderStyle = FormBorderStyle.None;
            formBG.Opacity = 0.60;
            formBG.BackColor = Color.Black;

            formBG.Location = area.Location;
            formBG.Size = area.Size;

            formBG.ShowInTaskbar = false;
            formBG.TopMost = false;

            return formBG;
        }

        public VerificarUsuario DisplayFormVerificarUsuario()
        {
            Rectangle area = this.GetAreaPContenido();

            VerificarUsuario frm = new VerificarUsuario();

            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = new System.Drawing.Point(
                area.Left + (area.Width - frm.Width) / 2,
                area.Top + (area.Height - frm.Height) / 2
            );

            return frm;
        }
    }
}
