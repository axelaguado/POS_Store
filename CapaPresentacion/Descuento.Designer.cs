namespace WindowsFormsApp1.CapaPresentacion
{
    partial class Descuento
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BTNVolver = new System.Windows.Forms.Button();
            this.LVPrecioVentaActual = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.CBProducto = new System.Windows.Forms.ComboBox();
            this.LVDescuento = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TBPrecioVenta = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TBCantidad = new System.Windows.Forms.TextBox();
            this.LVPrecioCosto = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BTNBuscar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LTitulo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel1.Controls.Add(this.BTNVolver);
            this.panel1.Controls.Add(this.LVPrecioVentaActual);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.CBProducto);
            this.panel1.Controls.Add(this.LVDescuento);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.TBPrecioVenta);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.TBCantidad);
            this.panel1.Controls.Add(this.LVPrecioCosto);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.BTNBuscar);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(16, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(763, 504);
            this.panel1.TabIndex = 0;
            // 
            // BTNVolver
            // 
            this.BTNVolver.AutoSize = true;
            this.BTNVolver.BackColor = System.Drawing.Color.DarkTurquoise;
            this.BTNVolver.FlatAppearance.BorderSize = 0;
            this.BTNVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNVolver.Location = new System.Drawing.Point(236, 452);
            this.BTNVolver.Name = "BTNVolver";
            this.BTNVolver.Size = new System.Drawing.Size(143, 30);
            this.BTNVolver.TabIndex = 37;
            this.BTNVolver.Text = "Volver";
            this.BTNVolver.UseVisualStyleBackColor = false;
            this.BTNVolver.Click += new System.EventHandler(this.BTNVolver_Click);
            // 
            // LVPrecioVentaActual
            // 
            this.LVPrecioVentaActual.AutoSize = true;
            this.LVPrecioVentaActual.ForeColor = System.Drawing.SystemColors.Control;
            this.LVPrecioVentaActual.Location = new System.Drawing.Point(232, 229);
            this.LVPrecioVentaActual.Name = "LVPrecioVentaActual";
            this.LVPrecioVentaActual.Size = new System.Drawing.Size(14, 20);
            this.LVPrecioVentaActual.TabIndex = 36;
            this.LVPrecioVentaActual.Text = "-";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(50, 229);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(153, 20);
            this.label6.TabIndex = 35;
            this.label6.Text = "Precio Venta Actual:";
            // 
            // button1
            // 
            this.button1.AutoSize = true;
            this.button1.BackColor = System.Drawing.Color.DarkTurquoise;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(409, 452);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 30);
            this.button1.TabIndex = 34;
            this.button1.Text = "Agregar al Carrito";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.BTNAgregar_Click);
            // 
            // CBProducto
            // 
            this.CBProducto.FormattingEnabled = true;
            this.CBProducto.IntegralHeight = false;
            this.CBProducto.Location = new System.Drawing.Point(236, 99);
            this.CBProducto.Name = "CBProducto";
            this.CBProducto.Size = new System.Drawing.Size(366, 28);
            this.CBProducto.TabIndex = 33;
            this.CBProducto.Text = "Buscar por codigo o producto ...";
            this.CBProducto.SelectedIndexChanged += new System.EventHandler(this.CBProducto_SelectedIndexChanged);
            this.CBProducto.TextChanged += new System.EventHandler(this.CBProdoucto_TextChanged);
            // 
            // LVDescuento
            // 
            this.LVDescuento.AutoSize = true;
            this.LVDescuento.ForeColor = System.Drawing.SystemColors.Control;
            this.LVDescuento.Location = new System.Drawing.Point(232, 398);
            this.LVDescuento.Name = "LVDescuento";
            this.LVDescuento.Size = new System.Drawing.Size(14, 20);
            this.LVDescuento.TabIndex = 32;
            this.LVDescuento.Text = "-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(50, 398);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 31;
            this.label5.Text = "Descuento Final:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(50, 340);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 20);
            this.label4.TabIndex = 30;
            this.label4.Text = "Precio Venta ($):";
            // 
            // TBPrecioVenta
            // 
            this.TBPrecioVenta.Location = new System.Drawing.Point(236, 337);
            this.TBPrecioVenta.Name = "TBPrecioVenta";
            this.TBPrecioVenta.Size = new System.Drawing.Size(147, 26);
            this.TBPrecioVenta.TabIndex = 29;
            this.TBPrecioVenta.TextChanged += new System.EventHandler(this.TB_TextChanged);
            this.TBPrecioVenta.Validating += new System.ComponentModel.CancelEventHandler(this.TBPrecioVenta_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(50, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 28;
            this.label3.Text = "Cantidad:";
            // 
            // TBCantidad
            // 
            this.TBCantidad.Location = new System.Drawing.Point(236, 278);
            this.TBCantidad.Name = "TBCantidad";
            this.TBCantidad.Size = new System.Drawing.Size(147, 26);
            this.TBCantidad.TabIndex = 27;
            this.TBCantidad.TextChanged += new System.EventHandler(this.TBCantidad_TextChanged);
            this.TBCantidad.Validating += new System.ComponentModel.CancelEventHandler(this.TBCantidad_Validating);
            // 
            // LVPrecioCosto
            // 
            this.LVPrecioCosto.AutoSize = true;
            this.LVPrecioCosto.ForeColor = System.Drawing.SystemColors.Control;
            this.LVPrecioCosto.Location = new System.Drawing.Point(232, 174);
            this.LVPrecioCosto.Name = "LVPrecioCosto";
            this.LVPrecioCosto.Size = new System.Drawing.Size(14, 20);
            this.LVPrecioCosto.TabIndex = 26;
            this.LVPrecioCosto.Text = "-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(50, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 25;
            this.label2.Text = "Precio Costo:";
            // 
            // BTNBuscar
            // 
            this.BTNBuscar.BackColor = System.Drawing.Color.DarkTurquoise;
            this.BTNBuscar.FlatAppearance.BorderSize = 0;
            this.BTNBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNBuscar.Image = global::WindowsFormsApp1.Properties.Resources.lupa;
            this.BTNBuscar.Location = new System.Drawing.Point(621, 95);
            this.BTNBuscar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTNBuscar.Name = "BTNBuscar";
            this.BTNBuscar.Size = new System.Drawing.Size(42, 35);
            this.BTNBuscar.TabIndex = 24;
            this.BTNBuscar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(50, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Producto:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel2.Controls.Add(this.LTitulo);
            this.panel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(763, 40);
            this.panel2.TabIndex = 0;
            // 
            // LTitulo
            // 
            this.LTitulo.AutoSize = true;
            this.LTitulo.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LTitulo.Location = new System.Drawing.Point(3, 6);
            this.LTitulo.Name = "LTitulo";
            this.LTitulo.Size = new System.Drawing.Size(124, 29);
            this.LTitulo.TabIndex = 0;
            this.LTitulo.Text = "Descuento";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Descuento
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(800, 532);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Descuento";
            this.Text = "Descuento";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label LTitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LVPrecioCosto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BTNBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TBCantidad;
        private System.Windows.Forms.Label LVDescuento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TBPrecioVenta;
        private System.Windows.Forms.ComboBox CBProducto;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label LVPrecioVentaActual;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button BTNVolver;
    }
}