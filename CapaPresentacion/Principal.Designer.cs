namespace WindowsFormsApp1.CapaPresentacion
{
    partial class Principal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.PHeaderPrincipal = new System.Windows.Forms.Panel();
            this.LReloj = new System.Windows.Forms.Label();
            this.BBienvenida = new System.Windows.Forms.Button();
            this.PBMaximizar = new System.Windows.Forms.PictureBox();
            this.PBMinimizar = new System.Windows.Forms.PictureBox();
            this.PBRestaurar = new System.Windows.Forms.PictureBox();
            this.PBCerrarPrincipal = new System.Windows.Forms.PictureBox();
            this.PMenu = new System.Windows.Forms.Panel();
            this.BGestionProveedor = new System.Windows.Forms.Button();
            this.panel10 = new System.Windows.Forms.Panel();
            this.BTGastos = new System.Windows.Forms.Button();
            this.BTGestionCompras = new System.Windows.Forms.Button();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BCerrarSession = new System.Windows.Forms.Button();
            this.BBackUp = new System.Windows.Forms.Button();
            this.BReportes = new System.Windows.Forms.Button();
            this.BVentas = new System.Windows.Forms.Button();
            this.BGestionProductos = new System.Windows.Forms.Button();
            this.BGestionClientes = new System.Windows.Forms.Button();
            this.BGestionUsuarios = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.PContenidos = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.PHeaderPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBMaximizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBRestaurar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCerrarPrincipal)).BeginInit();
            this.PMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.PContenidos.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel12.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.panel13.SuspendLayout();
            this.SuspendLayout();
            // 
            // PHeaderPrincipal
            // 
            this.PHeaderPrincipal.BackColor = System.Drawing.Color.DarkTurquoise;
            this.PHeaderPrincipal.Controls.Add(this.LReloj);
            this.PHeaderPrincipal.Controls.Add(this.BBienvenida);
            this.PHeaderPrincipal.Controls.Add(this.PBMaximizar);
            this.PHeaderPrincipal.Controls.Add(this.PBMinimizar);
            this.PHeaderPrincipal.Controls.Add(this.PBRestaurar);
            this.PHeaderPrincipal.Controls.Add(this.PBCerrarPrincipal);
            this.PHeaderPrincipal.Dock = System.Windows.Forms.DockStyle.Top;
            this.PHeaderPrincipal.Location = new System.Drawing.Point(0, 0);
            this.PHeaderPrincipal.Name = "PHeaderPrincipal";
            this.PHeaderPrincipal.Size = new System.Drawing.Size(900, 32);
            this.PHeaderPrincipal.TabIndex = 0;
            this.PHeaderPrincipal.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PHeaderPrincipal_MouseDown);
            // 
            // LReloj
            // 
            this.LReloj.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.LReloj.AutoSize = true;
            this.LReloj.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LReloj.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LReloj.Location = new System.Drawing.Point(428, 9);
            this.LReloj.Name = "LReloj";
            this.LReloj.Size = new System.Drawing.Size(43, 16);
            this.LReloj.TabIndex = 15;
            this.LReloj.Text = "00:00";
            // 
            // BBienvenida
            // 
            this.BBienvenida.AutoSize = true;
            this.BBienvenida.FlatAppearance.BorderSize = 0;
            this.BBienvenida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BBienvenida.Location = new System.Drawing.Point(3, 5);
            this.BBienvenida.Name = "BBienvenida";
            this.BBienvenida.Size = new System.Drawing.Size(83, 23);
            this.BBienvenida.TabIndex = 5;
            this.BBienvenida.Text = "button1";
            this.BBienvenida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BBienvenida.UseVisualStyleBackColor = true;
            // 
            // PBMaximizar
            // 
            this.PBMaximizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PBMaximizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBMaximizar.Image = ((System.Drawing.Image)(resources.GetObject("PBMaximizar.Image")));
            this.PBMaximizar.Location = new System.Drawing.Point(851, 4);
            this.PBMaximizar.Name = "PBMaximizar";
            this.PBMaximizar.Size = new System.Drawing.Size(20, 24);
            this.PBMaximizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBMaximizar.TabIndex = 4;
            this.PBMaximizar.TabStop = false;
            this.PBMaximizar.Click += new System.EventHandler(this.PBMaximizar_Click);
            // 
            // PBMinimizar
            // 
            this.PBMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PBMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("PBMinimizar.Image")));
            this.PBMinimizar.Location = new System.Drawing.Point(832, 12);
            this.PBMinimizar.Name = "PBMinimizar";
            this.PBMinimizar.Size = new System.Drawing.Size(13, 24);
            this.PBMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBMinimizar.TabIndex = 4;
            this.PBMinimizar.TabStop = false;
            this.PBMinimizar.Click += new System.EventHandler(this.BMinimizar_Click);
            // 
            // PBRestaurar
            // 
            this.PBRestaurar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PBRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBRestaurar.Image = ((System.Drawing.Image)(resources.GetObject("PBRestaurar.Image")));
            this.PBRestaurar.Location = new System.Drawing.Point(851, 4);
            this.PBRestaurar.Name = "PBRestaurar";
            this.PBRestaurar.Size = new System.Drawing.Size(20, 24);
            this.PBRestaurar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBRestaurar.TabIndex = 2;
            this.PBRestaurar.TabStop = false;
            this.PBRestaurar.Visible = false;
            this.PBRestaurar.Click += new System.EventHandler(this.PBRestaurar_Click);
            // 
            // PBCerrarPrincipal
            // 
            this.PBCerrarPrincipal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PBCerrarPrincipal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBCerrarPrincipal.Image = ((System.Drawing.Image)(resources.GetObject("PBCerrarPrincipal.Image")));
            this.PBCerrarPrincipal.Location = new System.Drawing.Point(877, 3);
            this.PBCerrarPrincipal.Name = "PBCerrarPrincipal";
            this.PBCerrarPrincipal.Size = new System.Drawing.Size(20, 24);
            this.PBCerrarPrincipal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBCerrarPrincipal.TabIndex = 1;
            this.PBCerrarPrincipal.TabStop = false;
            this.PBCerrarPrincipal.Click += new System.EventHandler(this.PBCerrarPrincipal_Click);
            // 
            // PMenu
            // 
            this.PMenu.BackColor = System.Drawing.Color.DarkSlateGray;
            this.PMenu.Controls.Add(this.BGestionProveedor);
            this.PMenu.Controls.Add(this.panel10);
            this.PMenu.Controls.Add(this.BTGastos);
            this.PMenu.Controls.Add(this.BTGestionCompras);
            this.PMenu.Controls.Add(this.panel9);
            this.PMenu.Controls.Add(this.panel2);
            this.PMenu.Controls.Add(this.panel3);
            this.PMenu.Controls.Add(this.panel4);
            this.PMenu.Controls.Add(this.panel5);
            this.PMenu.Controls.Add(this.panel6);
            this.PMenu.Controls.Add(this.panel7);
            this.PMenu.Controls.Add(this.panel8);
            this.PMenu.Controls.Add(this.panel1);
            this.PMenu.Controls.Add(this.BCerrarSession);
            this.PMenu.Controls.Add(this.BBackUp);
            this.PMenu.Controls.Add(this.BReportes);
            this.PMenu.Controls.Add(this.BVentas);
            this.PMenu.Controls.Add(this.BGestionProductos);
            this.PMenu.Controls.Add(this.BGestionClientes);
            this.PMenu.Controls.Add(this.BGestionUsuarios);
            this.PMenu.Controls.Add(this.pictureBox1);
            this.PMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.PMenu.Location = new System.Drawing.Point(0, 32);
            this.PMenu.Margin = new System.Windows.Forms.Padding(5);
            this.PMenu.Name = "PMenu";
            this.PMenu.Size = new System.Drawing.Size(208, 536);
            this.PMenu.TabIndex = 1;
            // 
            // BGestionProveedor
            // 
            this.BGestionProveedor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BGestionProveedor.FlatAppearance.BorderSize = 0;
            this.BGestionProveedor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BGestionProveedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BGestionProveedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BGestionProveedor.ForeColor = System.Drawing.SystemColors.Control;
            this.BGestionProveedor.Location = new System.Drawing.Point(12, 166);
            this.BGestionProveedor.Name = "BGestionProveedor";
            this.BGestionProveedor.Size = new System.Drawing.Size(196, 32);
            this.BGestionProveedor.TabIndex = 14;
            this.BGestionProveedor.Text = "Gestion de Proveedores";
            this.BGestionProveedor.UseVisualStyleBackColor = true;
            this.BGestionProveedor.Click += new System.EventHandler(this.BGestionProveedor_Click);
            // 
            // panel10
            // 
            this.panel10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel10.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel10.Location = new System.Drawing.Point(0, 495);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(12, 32);
            this.panel10.TabIndex = 13;
            // 
            // BTGastos
            // 
            this.BTGastos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTGastos.FlatAppearance.BorderSize = 0;
            this.BTGastos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BTGastos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTGastos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTGastos.ForeColor = System.Drawing.SystemColors.Control;
            this.BTGastos.Location = new System.Drawing.Point(12, 307);
            this.BTGastos.Name = "BTGastos";
            this.BTGastos.Size = new System.Drawing.Size(196, 32);
            this.BTGastos.TabIndex = 12;
            this.BTGastos.Text = "Gastos";
            this.BTGastos.UseVisualStyleBackColor = true;
            this.BTGastos.Click += new System.EventHandler(this.BTGastos_Click);
            // 
            // BTGestionCompras
            // 
            this.BTGestionCompras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BTGestionCompras.FlatAppearance.BorderSize = 0;
            this.BTGestionCompras.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BTGestionCompras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTGestionCompras.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTGestionCompras.ForeColor = System.Drawing.SystemColors.Control;
            this.BTGestionCompras.Location = new System.Drawing.Point(12, 260);
            this.BTGestionCompras.Name = "BTGestionCompras";
            this.BTGestionCompras.Size = new System.Drawing.Size(196, 32);
            this.BTGestionCompras.TabIndex = 11;
            this.BTGestionCompras.Text = "Gestion de Compras";
            this.BTGestionCompras.UseVisualStyleBackColor = true;
            this.BTGestionCompras.Click += new System.EventHandler(this.BTGestionCompras_Click);
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel9.Location = new System.Drawing.Point(0, 307);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(12, 32);
            this.panel9.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel2.Location = new System.Drawing.Point(0, 260);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(12, 32);
            this.panel2.TabIndex = 9;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel3.Location = new System.Drawing.Point(0, 448);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(12, 32);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel4.Location = new System.Drawing.Point(0, 401);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(12, 32);
            this.panel4.TabIndex = 1;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel5.Location = new System.Drawing.Point(0, 354);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(12, 32);
            this.panel5.TabIndex = 1;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel6.Location = new System.Drawing.Point(0, 213);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(12, 32);
            this.panel6.TabIndex = 1;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel7.Location = new System.Drawing.Point(0, 166);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(12, 32);
            this.panel7.TabIndex = 1;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel8.Location = new System.Drawing.Point(0, 119);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(12, 32);
            this.panel8.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel1.Location = new System.Drawing.Point(0, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(12, 32);
            this.panel1.TabIndex = 0;
            // 
            // BCerrarSession
            // 
            this.BCerrarSession.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BCerrarSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BCerrarSession.FlatAppearance.BorderSize = 0;
            this.BCerrarSession.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BCerrarSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BCerrarSession.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BCerrarSession.ForeColor = System.Drawing.SystemColors.Control;
            this.BCerrarSession.Location = new System.Drawing.Point(12, 495);
            this.BCerrarSession.Name = "BCerrarSession";
            this.BCerrarSession.Size = new System.Drawing.Size(196, 32);
            this.BCerrarSession.TabIndex = 8;
            this.BCerrarSession.Text = "Cerrar Sesion";
            this.BCerrarSession.UseVisualStyleBackColor = true;
            this.BCerrarSession.Click += new System.EventHandler(this.BCerrarSession_Click);
            // 
            // BBackUp
            // 
            this.BBackUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BBackUp.FlatAppearance.BorderSize = 0;
            this.BBackUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BBackUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BBackUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BBackUp.ForeColor = System.Drawing.SystemColors.Control;
            this.BBackUp.Location = new System.Drawing.Point(12, 448);
            this.BBackUp.Name = "BBackUp";
            this.BBackUp.Size = new System.Drawing.Size(196, 32);
            this.BBackUp.TabIndex = 7;
            this.BBackUp.Text = "Back Up";
            this.BBackUp.UseVisualStyleBackColor = true;
            this.BBackUp.Click += new System.EventHandler(this.BBackUp_Click);
            // 
            // BReportes
            // 
            this.BReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BReportes.FlatAppearance.BorderSize = 0;
            this.BReportes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BReportes.ForeColor = System.Drawing.SystemColors.Control;
            this.BReportes.Location = new System.Drawing.Point(12, 401);
            this.BReportes.Name = "BReportes";
            this.BReportes.Size = new System.Drawing.Size(196, 32);
            this.BReportes.TabIndex = 6;
            this.BReportes.Text = "Reportes";
            this.BReportes.UseVisualStyleBackColor = true;
            this.BReportes.Click += new System.EventHandler(this.BReportes_Click);
            // 
            // BVentas
            // 
            this.BVentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BVentas.FlatAppearance.BorderSize = 0;
            this.BVentas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BVentas.ForeColor = System.Drawing.SystemColors.Control;
            this.BVentas.Location = new System.Drawing.Point(12, 354);
            this.BVentas.Name = "BVentas";
            this.BVentas.Size = new System.Drawing.Size(196, 32);
            this.BVentas.TabIndex = 5;
            this.BVentas.Text = "Ventas";
            this.BVentas.UseVisualStyleBackColor = true;
            this.BVentas.Click += new System.EventHandler(this.BVentas_Click);
            // 
            // BGestionProductos
            // 
            this.BGestionProductos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BGestionProductos.FlatAppearance.BorderSize = 0;
            this.BGestionProductos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BGestionProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BGestionProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BGestionProductos.ForeColor = System.Drawing.SystemColors.Control;
            this.BGestionProductos.Location = new System.Drawing.Point(12, 213);
            this.BGestionProductos.Name = "BGestionProductos";
            this.BGestionProductos.Size = new System.Drawing.Size(196, 32);
            this.BGestionProductos.TabIndex = 4;
            this.BGestionProductos.Text = "Gestion de Productos";
            this.BGestionProductos.UseVisualStyleBackColor = true;
            this.BGestionProductos.Click += new System.EventHandler(this.BGestionProductos_Click);
            // 
            // BGestionClientes
            // 
            this.BGestionClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BGestionClientes.FlatAppearance.BorderSize = 0;
            this.BGestionClientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BGestionClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BGestionClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BGestionClientes.ForeColor = System.Drawing.SystemColors.Control;
            this.BGestionClientes.Location = new System.Drawing.Point(12, 119);
            this.BGestionClientes.Name = "BGestionClientes";
            this.BGestionClientes.Size = new System.Drawing.Size(196, 32);
            this.BGestionClientes.TabIndex = 3;
            this.BGestionClientes.Text = "Gestion de Clientes";
            this.BGestionClientes.UseVisualStyleBackColor = true;
            this.BGestionClientes.Click += new System.EventHandler(this.BGestionClientes_Click);
            // 
            // BGestionUsuarios
            // 
            this.BGestionUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BGestionUsuarios.FlatAppearance.BorderSize = 0;
            this.BGestionUsuarios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkTurquoise;
            this.BGestionUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BGestionUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BGestionUsuarios.ForeColor = System.Drawing.SystemColors.Control;
            this.BGestionUsuarios.Location = new System.Drawing.Point(12, 72);
            this.BGestionUsuarios.Name = "BGestionUsuarios";
            this.BGestionUsuarios.Size = new System.Drawing.Size(196, 32);
            this.BGestionUsuarios.TabIndex = 2;
            this.BGestionUsuarios.Text = "Gestion de Usuarios";
            this.BGestionUsuarios.UseVisualStyleBackColor = true;
            this.BGestionUsuarios.Click += new System.EventHandler(this.BGestionUsuarios_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(208, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // PContenidos
            // 
            this.PContenidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PContenidos.BackColor = System.Drawing.Color.DimGray;
            this.PContenidos.Controls.Add(this.tableLayoutPanel1);
            this.PContenidos.ForeColor = System.Drawing.SystemColors.ControlText;
            this.PContenidos.Location = new System.Drawing.Point(208, 32);
            this.PContenidos.Name = "PContenidos";
            this.PContenidos.Size = new System.Drawing.Size(692, 536);
            this.PContenidos.TabIndex = 0;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 0, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(8, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(672, 517);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Controls.Add(this.pictureBox2, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(137, 106);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(397, 304);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(135, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(126, 95);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel3, 3);
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Controls.Add(this.panel11, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel12, 0, 1);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 104);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(391, 95);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // panel11
            // 
            this.panel11.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.SetColumnSpan(this.panel11, 3);
            this.panel11.Controls.Add(this.label1);
            this.panel11.Location = new System.Drawing.Point(3, 3);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(385, 41);
            this.panel11.TabIndex = 0;
            // 
            // panel12
            // 
            this.panel12.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.SetColumnSpan(this.panel12, 3);
            this.panel12.Controls.Add(this.label2);
            this.panel12.Location = new System.Drawing.Point(3, 50);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(385, 42);
            this.panel12.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(108, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sistema de Gestion POS";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(60, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(269, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleccione una opcion del menu lateral para comenzar!";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel4, 3);
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.panel13, 1, 2);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 416);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.97959F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.02041F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(666, 98);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // panel13
            // 
            this.panel13.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel13.Controls.Add(this.label3);
            this.panel13.Location = new System.Drawing.Point(336, 80);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(327, 15);
            this.panel13.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(287, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "v1.0.0";
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(900, 568);
            this.Controls.Add(this.PContenidos);
            this.Controls.Add(this.PMenu);
            this.Controls.Add(this.PHeaderPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Principal";
            this.PHeaderPrincipal.ResumeLayout(false);
            this.PHeaderPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBMaximizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBRestaurar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCerrarPrincipal)).EndInit();
            this.PMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.PContenidos.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.panel13.ResumeLayout(false);
            this.panel13.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PHeaderPrincipal;
        private System.Windows.Forms.Panel PMenu;
        private System.Windows.Forms.Panel PContenidos;
        private System.Windows.Forms.PictureBox PBMaximizar;
        private System.Windows.Forms.PictureBox PBRestaurar;
        private System.Windows.Forms.PictureBox PBCerrarPrincipal;
        private System.Windows.Forms.PictureBox PBMinimizar;
        private System.Windows.Forms.Button BCerrarSession;
        private System.Windows.Forms.Button BBackUp;
        private System.Windows.Forms.Button BReportes;
        private System.Windows.Forms.Button BVentas;
        private System.Windows.Forms.Button BGestionProductos;
        private System.Windows.Forms.Button BGestionClientes;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button BGestionUsuarios;
        private System.Windows.Forms.Button BBienvenida;
        private System.Windows.Forms.Button BTGastos;
        private System.Windows.Forms.Button BTGestionCompras;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Button BGestionProveedor;
        private System.Windows.Forms.Label LReloj;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label label3;
    }
}