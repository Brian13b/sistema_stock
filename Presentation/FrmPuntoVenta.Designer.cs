namespace Presentation
{
    partial class FrmPuntoVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPuntoVenta));
            lblCodigo = new Label();
            txtCodigoProducto = new TextBox();
            btnAgregar = new Button();
            dgvCarrito = new DataGridView();
            lblTotal = new Label();
            cmbClientes = new ComboBox();
            btnPendiente = new Button();
            btnConfirmar = new Button();
            btnQuitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(30, 35);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(150, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo del Producto:";
            // 
            // txtCodigoProducto
            // 
            txtCodigoProducto.BackColor = Color.White;
            txtCodigoProducto.BorderStyle = BorderStyle.FixedSingle;
            txtCodigoProducto.Font = new Font("Segoe UI", 10F);
            txtCodigoProducto.Location = new Point(229, 30);
            txtCodigoProducto.Name = "txtCodigoProducto";
            txtCodigoProducto.Size = new Size(190, 30);
            txtCodigoProducto.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Linen;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Location = new Point(469, 24);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(120, 40);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(30, 90);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(1288, 521);
            dgvCarrito.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(1118, 646);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(180, 41);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: $0.00";
            // 
            // cmbClientes
            // 
            cmbClientes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmbClientes.BackColor = Color.White;
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientes.Font = new Font("Segoe UI", 10F);
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(30, 646);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(190, 31);
            cmbClientes.TabIndex = 5;
            // 
            // btnPendiente
            // 
            btnPendiente.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPendiente.BackColor = Color.Linen;
            btnPendiente.FlatAppearance.BorderSize = 0;
            btnPendiente.FlatStyle = FlatStyle.Flat;
            btnPendiente.Font = new Font("Segoe UI", 9F);
            btnPendiente.Location = new Point(809, 626);
            btnPendiente.Name = "btnPendiente";
            btnPendiente.Size = new Size(170, 40);
            btnPendiente.TabIndex = 6;
            btnPendiente.Text = "Venta Pendiente";
            btnPendiente.UseVisualStyleBackColor = false;
            btnPendiente.Click += btnPendiente_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmar.BackColor = Color.Linen;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F);
            btnConfirmar.Location = new Point(809, 672);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(170, 40);
            btnConfirmar.TabIndex = 7;
            btnConfirmar.Text = "Confirmar Venta";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = Color.Linen;
            btnQuitar.FlatAppearance.BorderSize = 0;
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Location = new Point(614, 25);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(120, 40);
            btnQuitar.TabIndex = 8;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // FrmPuntoVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1348, 721);
            Controls.Add(btnQuitar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnPendiente);
            Controls.Add(cmbClientes);
            Controls.Add(lblTotal);
            Controls.Add(dgvCarrito);
            Controls.Add(btnAgregar);
            Controls.Add(txtCodigoProducto);
            Controls.Add(lblCodigo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPuntoVenta";
            Text = "Punto de venta";
            Load += FrmPuntoVenta_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Button btnAgregar;
        public TextBox txtCodigoProducto;
        private DataGridView dgvCarrito;
        public Label lblTotal;
        private ComboBox cmbClientes;
        private Button btnPendiente;
        private Button btnConfirmar;
        private Button btnQuitar;
    }
}