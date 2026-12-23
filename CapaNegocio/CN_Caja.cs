using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaDatos;
using WindowsFormsApp1.CapaEntidad;

namespace WindowsFormsApp1.CapaNegocio
{
    public class CN_Caja
    {
        public Dictionary<string, string> validacion;

        public CN_Caja()
        {
            this.validacion = new Dictionary<string, string>();
        }

        public int CrearCaja(Caja _caja)
        {
            if (this.ValidarCaja(_caja).Count == 0)
            {
                using (var context = new MiDbContext())
                {

                    CajaDAO caja = new CajaDAO(context);
                    UsuarioDAO usuario = new UsuarioDAO(context);
                    usuario.Attach(_caja.usuario);
                    caja.CrearCaja(_caja);

                    return context.SaveChanges();
                }
            }

            return 0;
        }

        public decimal ObtenerMontoEgresos(Caja _caja)
        {
            List<Movimiento_caja> movimientos = _caja.movimientos.Where(m => m.estado_movimiento == true).ToList();

            if (movimientos == null || movimientos.Count == 0) return 0;

            return movimientos.Where(m => m.id_tipo == 1).Sum(m => m.monto_movimiento);
        }

        public decimal ObtenerImporteIngresos(Caja _caja)
        {
            List<Movimiento_caja> movimientos = _caja.movimientos.Where(m => m.estado_movimiento == true).ToList();

            if (movimientos == null || movimientos.Count == 0) return 0;

            return movimientos.Where(m => m.id_tipo == 2).Sum(m => m.monto_movimiento);
        }


        public decimal ObtenerImportePagosEfectivo(Caja _caja)
        {
            List<Pago> pagos = _caja.ventas.SelectMany(v => v.pagos).Where(p => p.estado_pago == true).ToList();

            if (pagos == null || pagos.Count == 0) return 0;

            return pagos.Where(p => p.id_metodo == 1).Sum(p => p.importe_pago);
        }

        public int UpdateCaja(Caja _caja)
        {
            if (this.ValidarCaja(_caja).Count == 0)
            {
                using (var context = new MiDbContext())
                {

                    CajaDAO caja = new CajaDAO(context);
                    UsuarioDAO usuario = new UsuarioDAO(context);
                    usuario.Attach(_caja.usuario);

                    caja.update_caja(_caja);

                    return context.SaveChanges();
                }
            }

            return 0;
        }

        public int UpdateCajaStateOff(Caja _caja)
        {
            if (this.ValidarCaja(_caja).Count == 0)
            {
                using (var context = new MiDbContext())
                {
                    CajaDAO caja = new CajaDAO(context);

                    _caja.estado_caja = false;

                    caja.update_caja(_caja);

                    return context.SaveChanges();
                }
            }

            return 0;
        }

        public Caja ObtenerCaja(int id_caja)
        {
            using (var context = new MiDbContext())
            {
                CajaDAO caja = new CajaDAO(context);
                return caja.GetCaja(id_caja);
            }
        }

        public Caja ObtenerCajaResumen(int id_caja)
        {
            using (var context = new MiDbContext())
            {
                CajaDAO caja = new CajaDAO(context);
                return caja.GetCajaResumen(id_caja);
            }
        }


        public async Task<List<Caja>> ObtenerCajas(CancellationToken token, string username, DateTime date, bool? estado_caja = null)
        {
            using (var context = new MiDbContext())
            {
                CajaDAO caja = new CajaDAO(context);
                return await caja.GetCajas(token, username, date, estado_caja);
            }
        }

        public void AttachCaja(Caja _caja)
        {
            using (var context = new MiDbContext())
            {
                CajaDAO caja = new CajaDAO(context);
                caja.Attach_caja(_caja);
            }
        }

        public Dictionary<string, string> ValidarCaja(Caja _caja)
        {
            this.validacion.Clear();

            this.ValidarUsuario(_caja.usuario);
            this.ValidarFechaApertura(_caja.fecha_apertura);
            this.ValidarFechaCierra(_caja.fecha_cierre, _caja.fecha_apertura);
            this.ValidarSaldoInicial(_caja.saldo_inicial);
            this.ValidarSaldoCierre(_caja.saldo_cierre);

            return this.validacion;
        }

        public Caja GetActiveCaja(int id_user)
        {
            using (var context = new MiDbContext())
            {
                CajaDAO caja = new CajaDAO(context);

                return caja.GetCajaActiva(id_user);
            }

        }

        public int ObtenerCantidadTickets(Caja caja)
        {
            if (caja != null)
            {
                List<Venta> ventas = caja.ventas.Where(v => v.estado_venta == true).ToList();

                int cantidad_tickets = ventas.Count;

                return cantidad_tickets;
            }

            return 0;
        }

        public decimal MontoVentasTotales(Caja caja)
        {
            if (caja != null)
            {
                List<Venta> ventas = caja.ventas.Where(v => v.estado_venta == true).ToList();

                decimal monto_total = ventas.Sum(v => v.monto_venta);

                return monto_total;
            }

            return 0;
        }


        public int UnidadesVendidas(Caja caja)
        {
            if (caja != null)
            {
                List<Venta> ventas = caja.ventas.Where(v => v.estado_venta == true).ToList();

                int unidades_vendidas = ventas.SelectMany(v => v.detalles)
                                             .Sum(d => d.cantidad_producto);

                return unidades_vendidas;
            }

            return 0;
        }

        public decimal ObtenerPagosEfectivo(Caja caja)
        {
            if (caja != null)
            {
                List<Pago> pagos = caja.ventas
                                        .SelectMany(v => v.pagos)
                                        .Where(p => p.estado_pago == true)
                                        .ToList();

                decimal pagos_efectivo = pagos.Where(p => p.id_metodo == 1).Sum(p => p.importe_pago);

                return pagos_efectivo;
            }

            return 0;
        }

        public decimal ObtenerPagosOtros(Caja caja)
        {
            if (caja != null)
            {
                List<Pago> pagos = caja.ventas
                                        .SelectMany(v => v.pagos)
                                        .Where(p => p.estado_pago == true)
                                        .ToList();

                decimal pagos_otros = pagos.Where(p => p.id_metodo != 1).Sum(p => p.importe_pago);

                return pagos_otros;
            }

            return 0;
        }


        public decimal ObtenerEgresos(Caja caja)
        {
            if (caja != null)
            {
                List<Movimiento_caja> movimientos = caja.movimientos.Where(m => m.estado_movimiento == true).ToList();

                decimal egresos = movimientos.Where(m => m.id_tipo == 1).Sum(m => m.monto_movimiento);

                return egresos;
            }

            return 0;
        }

        public decimal ObtenerIngresos(Caja caja)
        {
            if (caja != null)
            {
                List<Movimiento_caja> movimientos = caja.movimientos.Where(m => m.estado_movimiento == true).ToList();

                decimal ingresos = movimientos.Where(m => m.id_tipo == 2).Sum(m => m.monto_movimiento);

                return ingresos;
            }

            return 0;
        }

        public decimal ObtenerSaldoEsperado(Caja caja) 
        {
            if (caja != null) 
            {
                decimal saldo_esperado = caja.saldo_inicial + this.ObtenerPagosEfectivo(caja) + this.ObtenerIngresos(caja) - this.ObtenerEgresos(caja);

                return saldo_esperado;
            }

            return 0;
        }

        public void ValidarUsuario(Usuario _user)
        {
            if (_user == null)
            {
                this.validacion.Add("Usuario", "Se debe identificar el usuario responsable.");
            }
        }

        public void ValidarFechaApertura(DateTime fecha_apertura)
        {
            if (fecha_apertura == null)
            {
                this.validacion.Add("Fecha Apertura", "Se debe indicar la fecha y hora de apertura de la caja.");
            }
        }

        public void ValidarFechaCierra(DateTime? fecha_cierre, DateTime fecha_apertura)
        {
            if (fecha_cierre != null)
            {
                if (fecha_cierre < fecha_apertura)
                {
                    this.validacion.Add("Fecha Cierre", "El cierre debe ser posterior a la apertura de la caja");
                }
            }
        }

        public void ValidarSaldoInicial(decimal saldo_incial)
        {
            if (saldo_incial < 0)
            {
                this.validacion.Add("TBSaldoInicial", "El campo Saldo Inicial debe ser mayor o igual a cero.");
            }
            else if (decimal.Round(saldo_incial, 2) != saldo_incial)
            {
                this.validacion.Add("TBSaldoInicial", "El campo Saldo Inicial solo acepta valores con hasta dos decimales");
            }
        }

        public void ValidarSaldoCierre(decimal saldo_cierre)
        {
            if (saldo_cierre > 0)
            {
                if (decimal.Round(saldo_cierre, 2) != saldo_cierre)
                {
                    this.validacion.Add("Saldo Cierre", "El campo Saldo Cierre solo acepta valores con hasta dos decimales");
                }
            }

        }

        // Manejo de errores. 
        public Dictionary<string, string> unirDiccionarios(Dictionary<string, string> _diccionario)
        {
            if (_diccionario != null)
            {
                foreach (var error in _diccionario)
                {
                    validacion[error.Key] = error.Value; // Agrega o actualiza
                }
            }

            return validacion;
        }

        public Dictionary<string, string> GetErrors()
        {
            return this.validacion;
        }

        // Genenarador de archivo PDF
        public void GetResumenCierre(Caja caja_Cierre)
        {

            if (caja_Cierre == null)
            {
                MessageBox.Show("Hemos tenido un problema, no se pudo descargar el pdf.", "Atencion.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Cargar la plantilla HTML del PDF desde los recursos.
            // En este caso lo cargamos como string aunque tambien podria tratarse como binario.  

            // Path.Combine: Une las partes de la ruta(BaseDirectory, Plantillas, Factura.html) utilizando el separador de directorios correcto del sistema operativo(por ejemplo, \ en Windows o / en Linux / macOS
            // AppDomain.CurrentDomain.BaseDirectory: Obtiene la ruta base del directorio donde se ejecuta la aplicación, útil para encontrar archivos de configuración o plantillas adjuntas.
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plantilla", "Resumen_cerrados.html");

            if (!File.Exists(ruta))
            {
                MessageBox.Show("Plantilla no encontrada: " + ruta);
                return;
            }

            string Texto_Html = File.ReadAllText(ruta);

            // Manemos los datos.   
            // Nro. de Caja. 

            string id = "1000";
            int cifras = id.Count();

            string modelo = "#000000000000";

            string valor = modelo.Insert(modelo.Count() - cifras, id);
            valor = valor.Remove(modelo.Count());

            // Reemplazar los marcadores en el HTML con los datos de la caja y del usuario.

            // -----
            // Informacion General.
            Texto_Html = Texto_Html.Replace("{{usuario}}", caja_Cierre.usuario.empleado.nombreCompleto_empleado);
            Texto_Html = Texto_Html.Replace("{{fecha_apertura}}", caja_Cierre.fecha_apertura.ToString());
            Texto_Html = Texto_Html.Replace("{{fecha_cierre}}", caja_Cierre.fecha_cierre.HasValue ? caja_Cierre.fecha_cierre.ToString() : "---");

            // -----
            // Movimientos
            Texto_Html = Texto_Html.Replace("{{ingresos}}", this.ObtenerIngresos(caja_Cierre).ToString());
            Texto_Html = Texto_Html.Replace("{{egresos}}", this.ObtenerEgresos(caja_Cierre).ToString());

            // -----
            // Ventas
            Texto_Html = Texto_Html.Replace("{{cantidad_ventas}}", this.ObtenerCantidadTickets(caja_Cierre).ToString());
            Texto_Html = Texto_Html.Replace("{{cantidad_productos}}", this.UnidadesVendidas(caja_Cierre).ToString());
            Texto_Html = Texto_Html.Replace("{{ventas_total}}", this.MontoVentasTotales(caja_Cierre).ToString());

            // -----
            // Cobros  
            Texto_Html = Texto_Html.Replace("{{efectivo}}", this.ObtenerPagosEfectivo(caja_Cierre).ToString());
            Texto_Html = Texto_Html.Replace("{{otros}}", this.ObtenerPagosOtros(caja_Cierre).ToString());

            // -----
            // Saldo
            Texto_Html = Texto_Html.Replace("{{saldo_inicial}}", caja_Cierre.saldo_inicial.ToString());
            Texto_Html = Texto_Html.Replace("{{saldo_esperado}}", this.ObtenerSaldoEsperado(caja_Cierre).ToString());
            Texto_Html = Texto_Html.Replace("{{saldo_cierre}}", caja_Cierre.fecha_apertura.ToString());

            Texto_Html = Texto_Html.Replace("{{diferencia}}", (caja_Cierre.saldo_cierre - caja_Cierre.saldo_esperado).ToString());

            // Cargamos la Fecha de emision del documento.
            Texto_Html = Texto_Html.Replace("{{fecha_emision}}", DateTime.Now.ToString());

            // Mostrar un cuadro de diálogo para seleccionar la ubicación donde guardar el PDF
            SaveFileDialog savefile = new SaveFileDialog();

            savefile.FileName = string.Format("Resumen_cierre{0}.pdf", valor + DateTime.Today.ToString("ddMMyyyy"));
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
                    Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 25);

                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);

                    pdfDoc.Open();

                    // Leer el HTML y agregarlo al documento PDF
                    using (StringReader sr = new StringReader(Texto_Html))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                    }

                    // Cerrar el documento y el stream
                    pdfDoc.Close();

                    MessageBox.Show("El Resumen de caja se descargo correctamente.", "Descargado.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
