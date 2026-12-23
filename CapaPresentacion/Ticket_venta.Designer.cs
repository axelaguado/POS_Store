namespace WindowsFormsApp1.CapaPresentacion
{
    partial class Ticket_venta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ticket_venta));
            this.PTitulo = new System.Windows.Forms.Panel();
            this.BCerrar = new System.Windows.Forms.PictureBox();
            this.LTitulo = new System.Windows.Forms.Label();
            this.PTicket = new System.Windows.Forms.Panel();
            this.PCliente = new System.Windows.Forms.Panel();
            this.LVCliente = new System.Windows.Forms.Label();
            this.LVIdentificacion = new System.Windows.Forms.Label();
            this.LVDireccion = new System.Windows.Forms.Label();
            this.LVTelefono = new System.Windows.Forms.Label();
            this.LDireccion = new System.Windows.Forms.Label();
            this.LTelefono = new System.Windows.Forms.Label();
            this.LIdentificacionCliente = new System.Windows.Forms.Label();
            this.LCliente = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PVendedor = new System.Windows.Forms.Panel();
            this.LVVendedor = new System.Windows.Forms.Label();
            this.LVCaja = new System.Windows.Forms.Label();
            this.LVDate = new System.Windows.Forms.Label();
            this.LVTicket = new System.Windows.Forms.Label();
            this.LCaja = new System.Windows.Forms.Label();
            this.LVendedor = new System.Windows.Forms.Label();
            this.LDate = new System.Windows.Forms.Label();
            this.LTicket = new System.Windows.Forms.Label();
            this.LInfoVenta = new System.Windows.Forms.Label();
            this.BTNDescargar = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.LTotalPedido = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.CCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPrecioUnitario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.LVEstado = new System.Windows.Forms.Label();
            this.PTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BCerrar)).BeginInit();
            this.PTicket.SuspendLayout();
            this.PCliente.SuspendLayout();
            this.PVendedor.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // PTitulo
            // 
            this.PTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PTitulo.BackColor = System.Drawing.Color.DarkTurquoise;
            this.PTitulo.Controls.Add(this.BCerrar);
            this.PTitulo.Controls.Add(this.LTitulo);
            this.PTitulo.Location = new System.Drawing.Point(3, 1);
            this.PTitulo.Name = "PTitulo";
            this.PTitulo.Size = new System.Drawing.Size(707, 40);
            this.PTitulo.TabIndex = 0;
            this.PTitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.header_MouseDown);
            // 
            // BCerrar
            // 
            this.BCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BCerrar.Image = ((System.Drawing.Image)(resources.GetObject("BCerrar.Image")));
            this.BCerrar.Location = new System.Drawing.Point(667, 0);
            this.BCerrar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BCerrar.Name = "BCerrar";
            this.BCerrar.Size = new System.Drawing.Size(40, 35);
            this.BCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.BCerrar.TabIndex = 6;
            this.BCerrar.TabStop = false;
            this.BCerrar.Click += new System.EventHandler(this.BCerrar_Click);
            // 
            // LTitulo
            // 
            this.LTitulo.AutoSize = true;
            this.LTitulo.Font = new System.Drawing.Font("Franklin Gothic Medium", 12F);
            this.LTitulo.Location = new System.Drawing.Point(9, 3);
            this.LTitulo.Name = "LTitulo";
            this.LTitulo.Size = new System.Drawing.Size(76, 30);
            this.LTitulo.TabIndex = 0;
            this.LTitulo.Text = "Ticket";
            // 
            // PTicket
            // 
            this.PTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PTicket.BackColor = System.Drawing.SystemColors.Control;
            this.PTicket.Controls.Add(this.PCliente);
            this.PTicket.Controls.Add(this.PVendedor);
            this.PTicket.Controls.Add(this.BTNDescargar);
            this.PTicket.Controls.Add(this.panel3);
            this.PTicket.Location = new System.Drawing.Point(3, 37);
            this.PTicket.Name = "PTicket";
            this.PTicket.Size = new System.Drawing.Size(707, 700);
            this.PTicket.TabIndex = 1;
            // 
            // PCliente
            // 
            this.PCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PCliente.Controls.Add(this.LVCliente);
            this.PCliente.Controls.Add(this.LVIdentificacion);
            this.PCliente.Controls.Add(this.LVDireccion);
            this.PCliente.Controls.Add(this.LVTelefono);
            this.PCliente.Controls.Add(this.LDireccion);
            this.PCliente.Controls.Add(this.LTelefono);
            this.PCliente.Controls.Add(this.LIdentificacionCliente);
            this.PCliente.Controls.Add(this.LCliente);
            this.PCliente.Controls.Add(this.label2);
            this.PCliente.Location = new System.Drawing.Point(13, 166);
            this.PCliente.Name = "PCliente";
            this.PCliente.Size = new System.Drawing.Size(684, 146);
            this.PCliente.TabIndex = 6;
            // 
            // LVCliente
            // 
            this.LVCliente.AutoSize = true;
            this.LVCliente.Location = new System.Drawing.Point(27, 62);
            this.LVCliente.Name = "LVCliente";
            this.LVCliente.Size = new System.Drawing.Size(24, 20);
            this.LVCliente.TabIndex = 9;
            this.LVCliente.Text = "---";
            // 
            // LVIdentificacion
            // 
            this.LVIdentificacion.AutoSize = true;
            this.LVIdentificacion.Location = new System.Drawing.Point(27, 117);
            this.LVIdentificacion.Name = "LVIdentificacion";
            this.LVIdentificacion.Size = new System.Drawing.Size(24, 20);
            this.LVIdentificacion.TabIndex = 8;
            this.LVIdentificacion.Text = "---";
            // 
            // LVDireccion
            // 
            this.LVDireccion.AutoSize = true;
            this.LVDireccion.Location = new System.Drawing.Point(309, 117);
            this.LVDireccion.Name = "LVDireccion";
            this.LVDireccion.Size = new System.Drawing.Size(24, 20);
            this.LVDireccion.TabIndex = 7;
            this.LVDireccion.Text = "---";
            // 
            // LVTelefono
            // 
            this.LVTelefono.AutoSize = true;
            this.LVTelefono.Location = new System.Drawing.Point(309, 62);
            this.LVTelefono.Name = "LVTelefono";
            this.LVTelefono.Size = new System.Drawing.Size(24, 20);
            this.LVTelefono.TabIndex = 6;
            this.LVTelefono.Text = "---";
            // 
            // LDireccion
            // 
            this.LDireccion.AutoSize = true;
            this.LDireccion.Location = new System.Drawing.Point(309, 97);
            this.LDireccion.Name = "LDireccion";
            this.LDireccion.Size = new System.Drawing.Size(79, 20);
            this.LDireccion.TabIndex = 5;
            this.LDireccion.Text = "Direccion:";
            // 
            // LTelefono
            // 
            this.LTelefono.AutoSize = true;
            this.LTelefono.Location = new System.Drawing.Point(309, 42);
            this.LTelefono.Name = "LTelefono";
            this.LTelefono.Size = new System.Drawing.Size(75, 20);
            this.LTelefono.TabIndex = 4;
            this.LTelefono.Text = "Telefono:";
            // 
            // LIdentificacionCliente
            // 
            this.LIdentificacionCliente.AutoSize = true;
            this.LIdentificacionCliente.Location = new System.Drawing.Point(27, 97);
            this.LIdentificacionCliente.Name = "LIdentificacionCliente";
            this.LIdentificacionCliente.Size = new System.Drawing.Size(90, 20);
            this.LIdentificacionCliente.TabIndex = 3;
            this.LIdentificacionCliente.Text = "DNI / CUIT:";
            // 
            // LCliente
            // 
            this.LCliente.AutoSize = true;
            this.LCliente.Location = new System.Drawing.Point(27, 42);
            this.LCliente.Name = "LCliente";
            this.LCliente.Size = new System.Drawing.Size(168, 20);
            this.LCliente.TabIndex = 2;
            this.LCliente.Text = "Cliente / Razon Social:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F);
            this.label2.Location = new System.Drawing.Point(5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Informacion del Cliente:";
            // 
            // PVendedor
            // 
            this.PVendedor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PVendedor.Controls.Add(this.LVEstado);
            this.PVendedor.Controls.Add(this.label1);
            this.PVendedor.Controls.Add(this.LVVendedor);
            this.PVendedor.Controls.Add(this.LVCaja);
            this.PVendedor.Controls.Add(this.LVDate);
            this.PVendedor.Controls.Add(this.LVTicket);
            this.PVendedor.Controls.Add(this.LCaja);
            this.PVendedor.Controls.Add(this.LVendedor);
            this.PVendedor.Controls.Add(this.LDate);
            this.PVendedor.Controls.Add(this.LTicket);
            this.PVendedor.Controls.Add(this.LInfoVenta);
            this.PVendedor.Location = new System.Drawing.Point(12, 10);
            this.PVendedor.Name = "PVendedor";
            this.PVendedor.Size = new System.Drawing.Size(684, 150);
            this.PVendedor.TabIndex = 5;
            // 
            // LVVendedor
            // 
            this.LVVendedor.AutoSize = true;
            this.LVVendedor.Location = new System.Drawing.Point(310, 60);
            this.LVVendedor.Name = "LVVendedor";
            this.LVVendedor.Size = new System.Drawing.Size(24, 20);
            this.LVVendedor.TabIndex = 8;
            this.LVVendedor.Text = "---";
            // 
            // LVCaja
            // 
            this.LVCaja.AutoSize = true;
            this.LVCaja.Location = new System.Drawing.Point(310, 115);
            this.LVCaja.Name = "LVCaja";
            this.LVCaja.Size = new System.Drawing.Size(24, 20);
            this.LVCaja.TabIndex = 7;
            this.LVCaja.Text = "---";
            // 
            // LVDate
            // 
            this.LVDate.AutoSize = true;
            this.LVDate.Location = new System.Drawing.Point(28, 115);
            this.LVDate.Name = "LVDate";
            this.LVDate.Size = new System.Drawing.Size(24, 20);
            this.LVDate.TabIndex = 6;
            this.LVDate.Text = "---";
            // 
            // LVTicket
            // 
            this.LVTicket.AutoSize = true;
            this.LVTicket.Location = new System.Drawing.Point(28, 60);
            this.LVTicket.Name = "LVTicket";
            this.LVTicket.Size = new System.Drawing.Size(24, 20);
            this.LVTicket.TabIndex = 5;
            this.LVTicket.Text = "---";
            // 
            // LCaja
            // 
            this.LCaja.AutoSize = true;
            this.LCaja.Location = new System.Drawing.Point(310, 95);
            this.LCaja.Name = "LCaja";
            this.LCaja.Size = new System.Drawing.Size(45, 20);
            this.LCaja.TabIndex = 4;
            this.LCaja.Text = "Caja:";
            // 
            // LVendedor
            // 
            this.LVendedor.AutoSize = true;
            this.LVendedor.Location = new System.Drawing.Point(310, 40);
            this.LVendedor.Name = "LVendedor";
            this.LVendedor.Size = new System.Drawing.Size(83, 20);
            this.LVendedor.TabIndex = 3;
            this.LVendedor.Text = "Vendedor:";
            // 
            // LDate
            // 
            this.LDate.AutoSize = true;
            this.LDate.Location = new System.Drawing.Point(28, 95);
            this.LDate.Name = "LDate";
            this.LDate.Size = new System.Drawing.Size(108, 20);
            this.LDate.TabIndex = 2;
            this.LDate.Text = "Fecha y Hora:";
            // 
            // LTicket
            // 
            this.LTicket.AutoSize = true;
            this.LTicket.Location = new System.Drawing.Point(28, 40);
            this.LTicket.Name = "LTicket";
            this.LTicket.Size = new System.Drawing.Size(88, 20);
            this.LTicket.TabIndex = 1;
            this.LTicket.Text = "Nro. Ticket:";
            // 
            // LInfoVenta
            // 
            this.LInfoVenta.AutoSize = true;
            this.LInfoVenta.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F);
            this.LInfoVenta.Location = new System.Drawing.Point(5, 0);
            this.LInfoVenta.Name = "LInfoVenta";
            this.LInfoVenta.Size = new System.Drawing.Size(201, 25);
            this.LInfoVenta.TabIndex = 0;
            this.LInfoVenta.Text = "Informacion de Venta:";
            // 
            // BTNDescargar
            // 
            this.BTNDescargar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BTNDescargar.AutoSize = true;
            this.BTNDescargar.BackColor = System.Drawing.Color.DarkTurquoise;
            this.BTNDescargar.FlatAppearance.BorderSize = 0;
            this.BTNDescargar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNDescargar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BTNDescargar.Location = new System.Drawing.Point(255, 649);
            this.BTNDescargar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTNDescargar.Name = "BTNDescargar";
            this.BTNDescargar.Size = new System.Drawing.Size(194, 46);
            this.BTNDescargar.TabIndex = 4;
            this.BTNDescargar.Text = "Descargar PDF";
            this.BTNDescargar.UseVisualStyleBackColor = false;
            this.BTNDescargar.Click += new System.EventHandler(this.BTNDescargar_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.SystemColors.Control;
            this.panel3.Controls.Add(this.LTotalPedido);
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel3.Location = new System.Drawing.Point(12, 320);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(684, 324);
            this.panel3.TabIndex = 3;
            // 
            // LTotalPedido
            // 
            this.LTotalPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LTotalPedido.AutoSize = true;
            this.LTotalPedido.Location = new System.Drawing.Point(462, 290);
            this.LTotalPedido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LTotalPedido.Name = "LTotalPedido";
            this.LTotalPedido.Size = new System.Drawing.Size(44, 20);
            this.LTotalPedido.TabIndex = 8;
            this.LTotalPedido.Text = "Total";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.ColumnHeadersHeight = 30;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CCodigo,
            this.CProducto,
            this.CCantidad,
            this.CPrecioUnitario,
            this.CSubtotal});
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.Location = new System.Drawing.Point(9, 5);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(671, 266);
            this.dataGridView1.TabIndex = 0;
            // 
            // CCodigo
            // 
            this.CCodigo.HeaderText = "Codigo";
            this.CCodigo.MinimumWidth = 8;
            this.CCodigo.Name = "CCodigo";
            // 
            // CProducto
            // 
            this.CProducto.HeaderText = "Producto";
            this.CProducto.MinimumWidth = 8;
            this.CProducto.Name = "CProducto";
            // 
            // CCantidad
            // 
            this.CCantidad.HeaderText = "Cantidad";
            this.CCantidad.MinimumWidth = 8;
            this.CCantidad.Name = "CCantidad";
            // 
            // CPrecioUnitario
            // 
            this.CPrecioUnitario.HeaderText = "Precio Unitario";
            this.CPrecioUnitario.MinimumWidth = 8;
            this.CPrecioUnitario.Name = "CPrecioUnitario";
            // 
            // CSubtotal
            // 
            this.CSubtotal.HeaderText = "Subtotal";
            this.CSubtotal.MinimumWidth = 8;
            this.CSubtotal.Name = "CSubtotal";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(535, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Estado:";
            // 
            // LVEstado
            // 
            this.LVEstado.AutoSize = true;
            this.LVEstado.Location = new System.Drawing.Point(535, 60);
            this.LVEstado.Name = "LVEstado";
            this.LVEstado.Size = new System.Drawing.Size(24, 20);
            this.LVEstado.TabIndex = 10;
            this.LVEstado.Text = "---";
            // 
            // Ticket_venta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(712, 741);
            this.Controls.Add(this.PTicket);
            this.Controls.Add(this.PTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Ticket_venta";
            this.Text = "Ticket_venta";
            this.PTitulo.ResumeLayout(false);
            this.PTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BCerrar)).EndInit();
            this.PTicket.ResumeLayout(false);
            this.PTicket.PerformLayout();
            this.PCliente.ResumeLayout(false);
            this.PCliente.PerformLayout();
            this.PVendedor.ResumeLayout(false);
            this.PVendedor.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PTitulo;
        private System.Windows.Forms.Label LTitulo;
        private System.Windows.Forms.Panel PTicket;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label LTotalPedido;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button BTNDescargar;
        private System.Windows.Forms.Panel PCliente;
        private System.Windows.Forms.Panel PVendedor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LInfoVenta;
        private System.Windows.Forms.Label LIdentificacionCliente;
        private System.Windows.Forms.Label LCliente;
        private System.Windows.Forms.Label LDireccion;
        private System.Windows.Forms.Label LTelefono;
        private System.Windows.Forms.Label LTicket;
        private System.Windows.Forms.Label LCaja;
        private System.Windows.Forms.Label LVendedor;
        private System.Windows.Forms.Label LDate;
        private System.Windows.Forms.Label LVCliente;
        private System.Windows.Forms.Label LVIdentificacion;
        private System.Windows.Forms.Label LVDireccion;
        private System.Windows.Forms.Label LVTelefono;
        private System.Windows.Forms.Label LVVendedor;
        private System.Windows.Forms.Label LVCaja;
        private System.Windows.Forms.Label LVDate;
        private System.Windows.Forms.Label LVTicket;
        private System.Windows.Forms.PictureBox BCerrar;
        private System.Windows.Forms.DataGridViewTextBoxColumn CCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn CCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPrecioUnitario;
        private System.Windows.Forms.DataGridViewTextBoxColumn CSubtotal;
        private System.Windows.Forms.Label LVEstado;
        private System.Windows.Forms.Label label1;
    }
}