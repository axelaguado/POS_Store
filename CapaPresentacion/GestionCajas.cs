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
                cajas = await cn_caja.ObtenerCajas(token, DateTime.Now, string.Empty);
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

            List<Venta> ventas = cajas.SelectMany(c => c.ventas).ToList();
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
                EfectivoActual = "$ " + (caja.saldo_inicial + caja.ventas.SelectMany(v => v.pagos).Where(p => p.metodo.descripcion_metodo == "Efectivo").Sum(p => p.importe_pago) + cn_caja.ObtenerImporteIngresos(caja) - cn_caja.ObtenerMontoEgresos(caja) - cn_caja.ObtenerMontoVueltos(caja)),
                Ventas = "$ " + caja.ventas.Sum(v => v.monto_venta),
                Ganancias = "$ " + ( caja.ventas.SelectMany(v => v.detalles).Sum(d => d.subtotal) - caja.ventas.SelectMany(v => v.detalles).Sum(d => (d.precio_costo * d.cantidad_producto))),
            }).ToList();

            return tabla;
        }
         
        public void SetUpDGVCajas(List<Caja> cajas)
        { 
            this.DGVCajas.DataSource = null;
            this.DGVCajas.Columns.Clear();
            this.DGVCajas.Rows.Clear();

            this.DGVCajas.DataSource = LoadCajas(cajas);

            DataGridViewButtonColumn btnColumnCancelar = new DataGridViewButtonColumn();
            btnColumnCancelar.Name = "CAccion";
            btnColumnCancelar.HeaderText = "Accion";
            btnColumnCancelar.Text = "Accion";
            btnColumnCancelar.UseColumnTextForButtonValue = true;
            btnColumnCancelar.FlatStyle = FlatStyle.Standard;
            this.DGVCajas.Columns.Add(btnColumnCancelar);
            this.DGVCajas.Columns["CAccion"].HeaderCell.Style.BackColor = Color.LightCoral;
            this.DGVCajas.Columns["CAccion"].HeaderCell.Style.SelectionBackColor = Color.LightCoral; 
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

            try
            {
                string username = this.TBBusqueda.Text == "Buscar por usuario.." ? string.Empty : this.TBBusqueda.Text;
                DateTime date = this.dateTimePicker1.Value.Date;
                bool estado_caja = true;


                if (this.comboBox1.SelectedIndex > 0)
                {
                    if (this.comboBox1.SelectedIndex == 1) estado_caja = true;
                    if (this.comboBox1.SelectedIndex == 2) estado_caja = false;

                    this.SetUpDGVCajas(await cn_caja.ObtenerCajas(token, date, estado_caja, username));
                    return;
                }

                this.SetUpDGVCajas(await cn_caja.ObtenerCajas(token, date, username));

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
            if (this.TBBusqueda.Text.Equals("Buscar por identificacion ..."))
            {
                this.TBBusqueda.Text = "";
            }
        }

    }
}
