namespace Presentation
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            pnlMenu = new Panel();
            pictureBox1 = new PictureBox();
            btnCaja = new Button();
            btnClientes = new Button();
            btnVentas = new Button();
            btnStock = new Button();
            btnPuntoVenta = new Button();
            pnlContenedor = new Panel();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(40, 40, 40);
            pnlMenu.Controls.Add(pictureBox1);
            pnlMenu.Controls.Add(btnCaja);
            pnlMenu.Controls.Add(btnClientes);
            pnlMenu.Controls.Add(btnVentas);
            pnlMenu.Controls.Add(btnStock);
            pnlMenu.Controls.Add(btnPuntoVenta);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(160, 721);
            pnlMenu.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(20, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(120, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btnCaja
            // 
            btnCaja.BackColor = SystemColors.Menu;
            btnCaja.FlatAppearance.BorderSize = 0;
            btnCaja.FlatStyle = FlatStyle.Flat;
            btnCaja.Location = new Point(23, 460);
            btnCaja.Name = "btnCaja";
            btnCaja.Size = new Size(120, 40);
            btnCaja.TabIndex = 4;
            btnCaja.Text = "Caja Diaria";
            btnCaja.UseVisualStyleBackColor = false;
            btnCaja.Click += btnCaja_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = SystemColors.Menu;
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Location = new Point(23, 380);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(120, 40);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVentas
            // 
            btnVentas.BackColor = SystemColors.Menu;
            btnVentas.FlatAppearance.BorderSize = 0;
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.Location = new Point(23, 300);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(120, 40);
            btnVentas.TabIndex = 2;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnStock
            // 
            btnStock.BackColor = SystemColors.Menu;
            btnStock.FlatAppearance.BorderSize = 0;
            btnStock.FlatStyle = FlatStyle.Flat;
            btnStock.Location = new Point(20, 220);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(120, 40);
            btnStock.TabIndex = 1;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = false;
            btnStock.Click += btnStock_Click;
            // 
            // btnPuntoVenta
            // 
            btnPuntoVenta.BackColor = SystemColors.Menu;
            btnPuntoVenta.FlatAppearance.BorderSize = 0;
            btnPuntoVenta.FlatStyle = FlatStyle.Flat;
            btnPuntoVenta.Location = new Point(20, 140);
            btnPuntoVenta.Name = "btnPuntoVenta";
            btnPuntoVenta.Size = new Size(120, 40);
            btnPuntoVenta.TabIndex = 0;
            btnPuntoVenta.Text = "Punto Venta";
            btnPuntoVenta.UseVisualStyleBackColor = false;
            btnPuntoVenta.Click += btnPuntoVenta_Click;
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = SystemColors.ControlLightLight;
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(160, 0);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1188, 721);
            pnlContenedor.TabIndex = 1;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(pnlContenedor);
            Controls.Add(pnlMenu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPrincipal";
            Text = "Control de Stock y Ventas";
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        public Button btnCaja;
        public Button btnClientes;
        public Button btnVentas;
        public Button btnStock;
        public Button btnPuntoVenta;
        private Panel pnlContenedor;
        private PictureBox pictureBox1;
    }
}
