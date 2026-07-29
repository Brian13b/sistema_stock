namespace Presentation
{
    partial class FrmVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentas));
            pnlFiltro = new Panel();
            label2 = new Label();
            cmbFiltroCliente = new ComboBox();
            btnFiltrar = new Button();
            cmbFiltroEstado = new ComboBox();
            label1 = new Label();
            panel1 = new Panel();
            btnConfirmar = new Button();
            btnDevolver = new Button();
            dgvVentas = new DataGridView();
            dgvDetalles = new DataGridView();
            label3 = new Label();
            btnCancelarVenta = new Button();
            pnlFiltro.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // pnlFiltro
            // 
            pnlFiltro.Controls.Add(label2);
            pnlFiltro.Controls.Add(cmbFiltroCliente);
            pnlFiltro.Controls.Add(btnFiltrar);
            pnlFiltro.Controls.Add(cmbFiltroEstado);
            pnlFiltro.Controls.Add(label1);
            pnlFiltro.Dock = DockStyle.Left;
            pnlFiltro.Location = new Point(0, 0);
            pnlFiltro.Name = "pnlFiltro";
            pnlFiltro.Size = new Size(200, 721);
            pnlFiltro.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(60, 110);
            label2.Name = "label2";
            label2.Size = new Size(63, 23);
            label2.TabIndex = 4;
            label2.Text = "Cliente";
            // 
            // cmbFiltroCliente
            // 
            cmbFiltroCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroCliente.FormattingEnabled = true;
            cmbFiltroCliente.Location = new Point(10, 140);
            cmbFiltroCliente.Name = "cmbFiltroCliente";
            cmbFiltroCliente.Size = new Size(180, 28);
            cmbFiltroCliente.TabIndex = 3;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.Linen;
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Location = new Point(10, 200);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(180, 40);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "Buscar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(10, 60);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(180, 28);
            cmbFiltroEstado.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(60, 30);
            label1.Name = "label1";
            label1.Size = new Size(61, 23);
            label1.TabIndex = 0;
            label1.Text = "Estado";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancelarVenta);
            panel1.Controls.Add(btnConfirmar);
            panel1.Controls.Add(btnDevolver);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(1148, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 721);
            panel1.TabIndex = 2;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmar.Location = new Point(8, 517);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(180, 60);
            btnConfirmar.TabIndex = 1;
            btnConfirmar.Text = "Confirmar Venta";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDevolver.Location = new Point(8, 583);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(180, 60);
            btnDevolver.TabIndex = 0;
            btnDevolver.Text = "Devolver Prenda Seleccionada";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // dgvVentas
            // 
            dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(206, 0);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersWidth = 51;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(936, 395);
            dgvVentas.TabIndex = 2;
            dgvVentas.CellClick += dgvVentas_CellClick;
            // 
            // dgvDetalles
            // 
            dgvDetalles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(206, 421);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersWidth = 51;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(936, 300);
            dgvDetalles.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(206, 398);
            label3.Name = "label3";
            label3.Size = new Size(231, 20);
            label3.TabIndex = 5;
            label3.Text = "Prendas de la venta seleccionada:";
            // 
            // btnCancelarVenta
            // 
            btnCancelarVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelarVenta.Location = new Point(8, 649);
            btnCancelarVenta.Name = "btnCancelarVenta";
            btnCancelarVenta.Size = new Size(180, 60);
            btnCancelarVenta.TabIndex = 2;
            btnCancelarVenta.Text = "Cancelar Venta";
            btnCancelarVenta.UseVisualStyleBackColor = true;
            btnCancelarVenta.Click += btnCancelarVenta_Click;
            // 
            // FrmVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1348, 721);
            Controls.Add(dgvVentas);
            Controls.Add(dgvDetalles);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(pnlFiltro);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmVentas";
            Text = "Ventas";
            Load += FrmVentas_Load;
            pnlFiltro.ResumeLayout(false);
            pnlFiltro.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlFiltro;
        private Button btnFiltrar;
        private ComboBox cmbFiltroEstado;
        private Label label1;
        private Panel panel1;
        private DataGridView dgvVentas;
        private DataGridView dgvDetalles;
        private Label label3;
        private Button btnConfirmar;
        private Button btnDevolver;
        private Label label2;
        private ComboBox cmbFiltroCliente;
        private Button btnCancelarVenta;
    }
}