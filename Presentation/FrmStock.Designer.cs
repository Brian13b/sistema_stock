namespace Presentation
{
    partial class FrmStock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStock));
            pnlAgregarStock = new Panel();
            txtPrecioCosto = new TextBox();
            btnLimpiar = new Button();
            btnAgregar = new Button();
            txtCantidad = new TextBox();
            txtPrecio = new TextBox();
            txtColor = new TextBox();
            txtTalle = new TextBox();
            txtDescripcion = new TextBox();
            txtTitulo = new TextBox();
            txtCodigo = new TextBox();
            dgvStock = new DataGridView();
            pnlAgregarStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            SuspendLayout();
            // 
            // pnlAgregarStock
            // 
            pnlAgregarStock.BackColor = Color.DimGray;
            pnlAgregarStock.Controls.Add(txtPrecioCosto);
            pnlAgregarStock.Controls.Add(btnLimpiar);
            pnlAgregarStock.Controls.Add(btnAgregar);
            pnlAgregarStock.Controls.Add(txtCantidad);
            pnlAgregarStock.Controls.Add(txtPrecio);
            pnlAgregarStock.Controls.Add(txtColor);
            pnlAgregarStock.Controls.Add(txtTalle);
            pnlAgregarStock.Controls.Add(txtDescripcion);
            pnlAgregarStock.Controls.Add(txtTitulo);
            pnlAgregarStock.Controls.Add(txtCodigo);
            pnlAgregarStock.Dock = DockStyle.Left;
            pnlAgregarStock.Location = new Point(0, 0);
            pnlAgregarStock.Name = "pnlAgregarStock";
            pnlAgregarStock.Size = new Size(250, 721);
            pnlAgregarStock.TabIndex = 0;
            // 
            // txtPrecioCosto
            // 
            txtPrecioCosto.BackColor = Color.White;
            txtPrecioCosto.BorderStyle = BorderStyle.FixedSingle;
            txtPrecioCosto.Font = new Font("Segoe UI", 10F);
            txtPrecioCosto.ForeColor = SystemColors.ControlText;
            txtPrecioCosto.Location = new Point(25, 320);
            txtPrecioCosto.Name = "txtPrecioCosto";
            txtPrecioCosto.PlaceholderText = "Precio Costo";
            txtPrecioCosto.Size = new Size(200, 30);
            txtPrecioCosto.TabIndex = 9;
            txtPrecioCosto.TextAlign = HorizontalAlignment.Center;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLimpiar.BackColor = Color.Linen;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F);
            btnLimpiar.Location = new Point(25, 671);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(200, 40);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregar.BackColor = Color.Linen;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F);
            btnAgregar.Location = new Point(25, 621);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(200, 40);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Guardar Producto";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.BackColor = Color.White;
            txtCantidad.BorderStyle = BorderStyle.FixedSingle;
            txtCantidad.Font = new Font("Segoe UI", 10F);
            txtCantidad.ForeColor = SystemColors.ControlText;
            txtCantidad.Location = new Point(25, 440);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.PlaceholderText = "Cantidad";
            txtCantidad.Size = new Size(200, 30);
            txtCantidad.TabIndex = 6;
            txtCantidad.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = Color.White;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Font = new Font("Segoe UI", 10F);
            txtPrecio.ForeColor = SystemColors.ControlText;
            txtPrecio.Location = new Point(25, 380);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.PlaceholderText = "Precio Unitario";
            txtPrecio.Size = new Size(200, 30);
            txtPrecio.TabIndex = 5;
            txtPrecio.TextAlign = HorizontalAlignment.Center;
            // 
            // txtColor
            // 
            txtColor.BackColor = Color.White;
            txtColor.BorderStyle = BorderStyle.FixedSingle;
            txtColor.Font = new Font("Segoe UI", 10F);
            txtColor.ForeColor = SystemColors.ControlText;
            txtColor.Location = new Point(25, 260);
            txtColor.Name = "txtColor";
            txtColor.PlaceholderText = "Color";
            txtColor.Size = new Size(200, 30);
            txtColor.TabIndex = 4;
            txtColor.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTalle
            // 
            txtTalle.BackColor = Color.White;
            txtTalle.BorderStyle = BorderStyle.FixedSingle;
            txtTalle.Font = new Font("Segoe UI", 10F);
            txtTalle.ForeColor = SystemColors.ControlText;
            txtTalle.Location = new Point(25, 140);
            txtTalle.Name = "txtTalle";
            txtTalle.PlaceholderText = "Talle";
            txtTalle.Size = new Size(200, 30);
            txtTalle.TabIndex = 3;
            txtTalle.TextAlign = HorizontalAlignment.Center;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BackColor = Color.White;
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.ForeColor = SystemColors.ControlText;
            txtDescripcion.Location = new Point(25, 200);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PlaceholderText = "Descripcion";
            txtDescripcion.Size = new Size(200, 30);
            txtDescripcion.TabIndex = 2;
            txtDescripcion.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = Color.White;
            txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.ForeColor = SystemColors.ControlText;
            txtTitulo.Location = new Point(25, 80);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PlaceholderText = "Prenda";
            txtTitulo.Size = new Size(200, 30);
            txtTitulo.TabIndex = 1;
            txtTitulo.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.White;
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Font = new Font("Segoe UI", 10F);
            txtCodigo.ForeColor = SystemColors.ControlText;
            txtCodigo.Location = new Point(25, 20);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PlaceholderText = "Codigo";
            txtCodigo.Size = new Size(200, 30);
            txtCodigo.TabIndex = 0;
            txtCodigo.TextAlign = HorizontalAlignment.Center;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Dock = DockStyle.Fill;
            dgvStock.Location = new Point(250, 0);
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.Size = new Size(1098, 721);
            dgvStock.TabIndex = 1;
            dgvStock.CellClick += dgvStock_CellClick;
            // 
            // FrmStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(dgvStock);
            Controls.Add(pnlAgregarStock);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmStock";
            Text = "Stock";
            Load += FrmStock_Load;
            pnlAgregarStock.ResumeLayout(false);
            pnlAgregarStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAgregarStock;
        private TextBox txtCodigo;
        private TextBox txtCantidad;
        private TextBox txtPrecio;
        private TextBox txtColor;
        private TextBox txtTalle;
        private TextBox txtDescripcion;
        private TextBox txtTitulo;
        private DataGridView dgvStock;
        private Button btnLimpiar;
        public Button btnAgregar;
        private TextBox txtPrecioCosto;
    }
}