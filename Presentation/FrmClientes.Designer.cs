namespace Presentation
{
    partial class FrmClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClientes));
            gbNuevoCliente = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            btnGuardarCliente = new Button();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            pnlPago = new Panel();
            btnRegistrarPago = new Button();
            cmbMetodoPago = new ComboBox();
            txtMontoPago = new TextBox();
            label4 = new Label();
            label3 = new Label();
            lblDeuda = new Label();
            lblNombreSeleccionado = new Label();
            dgvClientes = new DataGridView();
            label1 = new Label();
            txtObservaciones = new TextBox();
            gbNuevoCliente.SuspendLayout();
            pnlPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // gbNuevoCliente
            // 
            gbNuevoCliente.Controls.Add(label1);
            gbNuevoCliente.Controls.Add(txtObservaciones);
            gbNuevoCliente.Controls.Add(label6);
            gbNuevoCliente.Controls.Add(label5);
            gbNuevoCliente.Controls.Add(btnGuardarCliente);
            gbNuevoCliente.Controls.Add(txtTelefono);
            gbNuevoCliente.Controls.Add(txtNombre);
            gbNuevoCliente.Dock = DockStyle.Left;
            gbNuevoCliente.Location = new Point(0, 0);
            gbNuevoCliente.Name = "gbNuevoCliente";
            gbNuevoCliente.Size = new Size(186, 721);
            gbNuevoCliente.TabIndex = 0;
            gbNuevoCliente.TabStop = false;
            gbNuevoCliente.Text = "Nuevo Cliente";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 130);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 4;
            label6.Text = "Telefono";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 40);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 3;
            label5.Text = "Nombre del Cliente";
            // 
            // btnGuardarCliente
            // 
            btnGuardarCliente.BackColor = Color.Linen;
            btnGuardarCliente.FlatAppearance.BorderSize = 0;
            btnGuardarCliente.FlatStyle = FlatStyle.Flat;
            btnGuardarCliente.Location = new Point(12, 310);
            btnGuardarCliente.Name = "btnGuardarCliente";
            btnGuardarCliente.Size = new Size(160, 40);
            btnGuardarCliente.TabIndex = 2;
            btnGuardarCliente.Text = "Agregar Cliente";
            btnGuardarCliente.UseVisualStyleBackColor = false;
            btnGuardarCliente.Click += btnGuardarCliente_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.White;
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(12, 160);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(160, 27);
            txtTelefono.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(12, 70);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(160, 27);
            txtNombre.TabIndex = 0;
            // 
            // pnlPago
            // 
            pnlPago.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlPago.Controls.Add(btnRegistrarPago);
            pnlPago.Controls.Add(cmbMetodoPago);
            pnlPago.Controls.Add(txtMontoPago);
            pnlPago.Controls.Add(label4);
            pnlPago.Controls.Add(label3);
            pnlPago.Controls.Add(lblDeuda);
            pnlPago.Controls.Add(lblNombreSeleccionado);
            pnlPago.Location = new Point(1048, 0);
            pnlPago.Name = "pnlPago";
            pnlPago.Size = new Size(301, 721);
            pnlPago.TabIndex = 1;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.BackColor = SystemColors.Menu;
            btnRegistrarPago.FlatAppearance.BorderSize = 0;
            btnRegistrarPago.FlatStyle = FlatStyle.Flat;
            btnRegistrarPago.Location = new Point(23, 287);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(160, 40);
            btnRegistrarPago.TabIndex = 6;
            btnRegistrarPago.Text = "Registrar Pago";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.BackColor = Color.White;
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(20, 225);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(160, 28);
            cmbMetodoPago.TabIndex = 5;
            // 
            // txtMontoPago
            // 
            txtMontoPago.BackColor = Color.White;
            txtMontoPago.Location = new Point(23, 153);
            txtMontoPago.Name = "txtMontoPago";
            txtMontoPago.Size = new Size(160, 27);
            txtMontoPago.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 202);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 3;
            label4.Text = "Método:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 130);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 2;
            label3.Text = "Monto a Pagar:";
            // 
            // lblDeuda
            // 
            lblDeuda.AutoSize = true;
            lblDeuda.Location = new Point(23, 78);
            lblDeuda.Name = "lblDeuda";
            lblDeuda.Size = new Size(132, 20);
            lblDeuda.TabIndex = 1;
            lblDeuda.Text = "Deuda Total: $0.00";
            // 
            // lblNombreSeleccionado
            // 
            lblNombreSeleccionado.AutoSize = true;
            lblNombreSeleccionado.Location = new Point(23, 34);
            lblNombreSeleccionado.Name = "lblNombreSeleccionado";
            lblNombreSeleccionado.Size = new Size(148, 20);
            lblNombreSeleccionado.TabIndex = 0;
            lblNombreSeleccionado.Text = "Seleccione un cliente";
            // 
            // dgvClientes
            // 
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(192, 0);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(850, 721);
            dgvClientes.TabIndex = 2;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 220);
            label1.Name = "label1";
            label1.Size = new Size(105, 20);
            label1.TabIndex = 6;
            label1.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.BackColor = Color.White;
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Location = new Point(12, 250);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(160, 27);
            txtObservaciones.TabIndex = 5;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1348, 721);
            Controls.Add(dgvClientes);
            Controls.Add(pnlPago);
            Controls.Add(gbNuevoCliente);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmClientes";
            Text = "Clientes";
            Load += FrmClientes_Load;
            gbNuevoCliente.ResumeLayout(false);
            gbNuevoCliente.PerformLayout();
            pnlPago.ResumeLayout(false);
            pnlPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbNuevoCliente;
        private Panel pnlPago;
        private DataGridView dgvClientes;
        private Label label6;
        private Label label5;
        private Button btnGuardarCliente;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private ComboBox cmbMetodoPago;
        private TextBox txtMontoPago;
        private Label label4;
        private Label label3;
        private Label lblDeuda;
        private Label lblNombreSeleccionado;
        private Button btnRegistrarPago;
        private Label label1;
        private TextBox txtObservaciones;
    }
}