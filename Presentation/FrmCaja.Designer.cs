namespace Presentation
{
    partial class FrmCaja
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
            label1 = new Label();
            dtpFecha = new DateTimePicker();
            btnBuscar = new Button();
            dgvMovimientos = new DataGridView();
            lblTotalEfectivo = new Label();
            lblTotalTransferencia = new Label();
            lblTotalGeneral = new Label();
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblIngresos = new Label();
            lblValorVenta = new Label();
            lblCapital = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 19);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 0;
            label1.Text = "Seleccionar fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(156, 17);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(129, 27);
            dtpFecha.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(306, 15);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(156, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Ver Movimientos";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(22, 65);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.RowHeadersWidth = 51;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.Size = new Size(908, 550);
            dgvMovimientos.TabIndex = 3;
            // 
            // lblTotalEfectivo
            // 
            lblTotalEfectivo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalEfectivo.AutoSize = true;
            lblTotalEfectivo.Location = new Point(20, 649);
            lblTotalEfectivo.Name = "lblTotalEfectivo";
            lblTotalEfectivo.Size = new Size(157, 20);
            lblTotalEfectivo.TabIndex = 4;
            lblTotalEfectivo.Text = "Efectivo en Caja: $0.00";
            // 
            // lblTotalTransferencia
            // 
            lblTotalTransferencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalTransferencia.AutoSize = true;
            lblTotalTransferencia.Location = new Point(250, 649);
            lblTotalTransferencia.Name = "lblTotalTransferencia";
            lblTotalTransferencia.Size = new Size(144, 20);
            lblTotalTransferencia.TabIndex = 5;
            lblTotalTransferencia.Text = "Transferencias: $0.00";
            // 
            // lblTotalGeneral
            // 
            lblTotalGeneral.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalGeneral.AutoSize = true;
            lblTotalGeneral.Location = new Point(509, 649);
            lblTotalGeneral.Name = "lblTotalGeneral";
            lblTotalGeneral.Size = new Size(151, 20);
            lblTotalGeneral.TabIndex = 6;
            lblTotalGeneral.Text = "TOTAL DEL DÍA: $0.00";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblIngresos);
            panel1.Controls.Add(lblValorVenta);
            panel1.Controls.Add(lblCapital);
            panel1.Location = new Point(927, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(421, 723);
            panel1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 296);
            label4.Name = "label4";
            label4.Size = new Size(189, 20);
            label4.TabIndex = 5;
            label4.Text = "Ingresos Totales (Histórico)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 173);
            label3.Name = "label3";
            label3.Size = new Size(192, 20);
            label3.TabIndex = 4;
            label3.Text = "Valor Total de Venta (Stock)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 67);
            label2.Name = "label2";
            label2.Size = new Size(179, 20);
            label2.TabIndex = 3;
            label2.Text = "Capital Invertido en Stock";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Location = new Point(72, 326);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(50, 20);
            lblIngresos.TabIndex = 2;
            lblIngresos.Tag = "Metrica";
            lblIngresos.Text = "label4";
            // 
            // lblValorVenta
            // 
            lblValorVenta.AutoSize = true;
            lblValorVenta.Location = new Point(72, 204);
            lblValorVenta.Name = "lblValorVenta";
            lblValorVenta.Size = new Size(50, 20);
            lblValorVenta.TabIndex = 1;
            lblValorVenta.Tag = "Metrica";
            lblValorVenta.Text = "label3";
            // 
            // lblCapital
            // 
            lblCapital.AutoSize = true;
            lblCapital.Location = new Point(72, 102);
            lblCapital.Name = "lblCapital";
            lblCapital.Size = new Size(50, 20);
            lblCapital.TabIndex = 0;
            lblCapital.Tag = "Metrica";
            lblCapital.Text = "label2";
            // 
            // FrmCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(panel1);
            Controls.Add(lblTotalGeneral);
            Controls.Add(lblTotalTransferencia);
            Controls.Add(lblTotalEfectivo);
            Controls.Add(dgvMovimientos);
            Controls.Add(btnBuscar);
            Controls.Add(dtpFecha);
            Controls.Add(label1);
            Name = "FrmCaja";
            Text = "Caja";
            Load += FrmCaja_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpFecha;
        private Button btnBuscar;
        private DataGridView dgvMovimientos;
        private Label lblTotalEfectivo;
        private Label lblTotalTransferencia;
        private Label lblTotalGeneral;
        private Panel panel1;
        public Label label3;
        private Label label2;
        private Label lblIngresos;
        public Label lblValorVenta;
        public Label lblCapital;
        private Label label4;
    }
}