using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidad;
using WindowsFormsApp1.CapaNegocio;
using WindowsFormsApp1.DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class GestionCajas : Form
    {
        public GestionVentas actual;
        public CancellationTokenSource cts;

        public GestionCajas(GestionVentas _actual)
        {
            InitializeComponent();
            this.cts = new CancellationTokenSource();
            this.actual = _actual;
            this.LoadInit();
        }

        public async void LoadInit()
        {
            this.cts.Cancel();
            this.cts = new CancellationTokenSource();
            var token = this.cts.Token;

            CN_Caja cn_caja = new CN_Caja();
            List<Caja> cajas = new List<Caja>();

            try
            {
                cajas = await cn_caja.ObtenerCajas(token, string.Empty, DateTime.Now, null);
                this.SetUpDGVCajas(cajas);
                this.LoadPanelInfo(cajas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("");
            }
        }

        public void LoadPanelInfo(List<Caja> cajas)
        {
            if (cajas == null || cajas.Count == 0) return;

            // List<Venta> ventas = cajas.SelectMany(c => c.ventas).ToList();
            List<Venta> ventas = cajas.SelectMany(c => c.ventas).Where(v => v.estado_venta == true).ToList();
            List<Detalle_venta> detalles = ventas.SelectMany(v => v.detalles).ToList();

            //Ventas
            decimal ventas_total = ventas.Sum(v => v.monto_venta);
            this.LVVentas.Text = "$ " + ventas_total;

            //Ganancias
            decimal costos_total = detalles.Sum(d => (d.precio_costo * d.cantidad_producto));
            decimal ganancias_brutas = ventas_total - costos_total;
            this.LVGanancias.Text = "$ " + ganancias_brutas;

            //Abiertas
            int abiertas = cajas.Where(c => c.estado_caja == true).Count();
            this.LVAbiertas.Text = abiertas.ToString();

            //Cerradas
            int cerradas = cajas.Where(c => c.estado_caja == false).Count();
            this.LVCerradas.Text = cerradas.ToString();
        }

        public object LoadCajas(List<Caja> cajas)
        {
            CN_Caja cn_caja = new CN_Caja();

            var tabla = cajas.Select((caja, index) => new
            {
                Caja = caja.id_caja,
                Empleado = caja.usuario.empleado.nombreCompleto_empleado,
                Apertura = caja.fecha_apertura.ToShortDateString() + " - " + caja.fecha_apertura.ToShortTimeString(),
                Estado = caja.estado_caja == true ? "Abierta" : "Cerrada",
                EfectivoApertura = "$ " + caja.saldo_inicial,
                EfectivoActual = "$ " + (caja.saldo_inicial + cn_caja.ObtenerImportePagosEfectivo(caja) + cn_caja.ObtenerImporteIngresos(caja) - cn_caja.ObtenerMontoEgresos(caja)),
                Ventas = "$ " + caja.ventas.Where(v => v.estado_venta == true).Sum(v => v.monto_venta),
                Ganancias = "$ " + (caja.ventas.Where(v => v.estado_venta == true).SelectMany(v => v.detalles).Sum(d => d.subtotal) - caja.ventas.Where(v => v.estado_venta == true).SelectMany(v => v.detalles).Sum(d => (d.precio_costo * d.cantidad_producto))),
            }).ToList();

            return tabla;
        }

        public void SetUpDGVCajas(List<Caja> cajas)
        {
            this.DGVCajas.DataSource = null;
            this.DGVCajas.Columns.Clear();
            this.DGVCajas.Rows.Clear();

            this.DGVCajas.DataSource = LoadCajas(cajas);

            DataGridViewButtonColumn btnColumnResumen = new DataGridViewButtonColumn();
            btnColumnResumen.Name = "CResumen";
            btnColumnResumen.HeaderText = "Resumen";
            btnColumnResumen.Text = "Ver Resumen";
            btnColumnResumen.UseColumnTextForButtonValue = true;
            btnColumnResumen.FlatStyle = FlatStyle.Standard;
            this.DGVCajas.Columns.Add(btnColumnResumen);
            this.DGVCajas.Columns["CResumen"].HeaderCell.Style.BackColor = Color.LightGreen;
            this.DGVCajas.Columns["CResumen"].HeaderCell.Style.SelectionBackColor = Color.LightGreen;
        }

        private void BTVolver_Click(object sender, EventArgs e)
        {
            this.actual.principal.AbrirFormHijo(this.actual);
        }

        public async Task FIltrarCajas()
        {
            this.cts.Cancel();
            this.cts = new CancellationTokenSource();
            var token = this.cts.Token;

            CN_Caja cn_caja = new CN_Caja();

            bool? estado = null;

            bool filter_estado_activo = !string.IsNullOrEmpty(this.CBEstado.Text) && !string.Equals(this.CBEstado.Text, "Todos") ? true : false;

            if (filter_estado_activo)
            {
                estado = string.Equals(this.CBEstado.Text, "Activos") ? true : false;
            }

            try
            {
                string username = string.IsNullOrEmpty(this.TBBusqueda.Text) || string.Equals(this.TBBusqueda.Text, "Buscar por usuario ...") ? string.Empty : this.TBBusqueda.Text;
                DateTime date = this.dateTimePicker1.Value.Date;

                List<Caja> cajas_filtradas = await cn_caja.ObtenerCajas(token, username, date, estado);

                this.SetUpDGVCajas(cajas_filtradas);
                this.LoadPanelInfo(cajas_filtradas);
            }
            catch (Exception) when (token.IsCancellationRequested)
            {
                // Atrapa TaskCanceledException, EntityCommandExecutionException, SqlException...
                // CUALQUIER error que haya ocurrido porque ESTE token específico fue cancelado.
            }
            catch (Exception ex)
            {
                // Solo llega acá si hubo un error REAL cuando el token NO fue cancelado.
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void TBBusqueda_TextChanged(object sender, EventArgs e)
        {
            await this.FIltrarCajas();
        }

        private async void BTNFiltrarCajas_Click(object sender, EventArgs e)
        {
            await this.FIltrarCajas();
        }

        private void TBBusqueda_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.TBBusqueda.Text.Equals("Buscar por usuario ..."))
            {
                this.TBBusqueda.Text = "";
            }
        }

        private void DGVCajas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgt = sender as DataGridView;

            // Evitar clics en el encabezado.
            if (e.RowIndex < 0) return;

            // Obtener el nombre de la columna clickeada
            string nombreColumna = dgt.Columns[e.ColumnIndex].Name;

            // Obtener el índice de la fila seleccionada
            int filaIndex = e.RowIndex;

            // Obtenemos la identificaicon de la caja para poder ver el resumen
            string caja = Convert.ToString(dgt.Rows[filaIndex].Cells["Caja"].Value);
            int.TryParse(caja, out int id_caja);

            // Dependiendo de la columna, ejecutar acciones
            if (nombreColumna == "CResumen")
            {
                DialogResult confirmacionEditar = MessageBox.Show(
                    "¿Esta seguro que desea ver el ersumen de esta caja?",
                    "Confirmación.",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmacionEditar == DialogResult.Yes)
                {
                    if (id_caja <= 0)
                    {
                        MessageBox.Show("No se puede mostrar el resumen de la caja seleccionada.", "Atencion.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    CN_Caja cn_caja = new CN_Caja();
                    Caja caja_encontrada = cn_caja.ObtenerCaja(id_caja);

                    if (caja_encontrada != null)
                    {
                        ResumenCaja resumen = new ResumenCaja(caja_encontrada.id_caja, this);
                        resumen.OnVolver += () => this.actual.principal.AbrirFormHijo(this);
                        this.actual.principal.AbrirFormHijo(resumen);
                    }
                    else 
                    {
                        MessageBox.Show("No se puede mostrar el resumen de la caja seleccionada.", "Atencion.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }


            }
        }

    }
}

