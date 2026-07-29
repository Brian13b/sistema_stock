using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmCantidad : Form
    {
        public int CantidadSeleccionada { get; private set; }
        private NumericUpDown nudCantidad;

        public FrmCantidad()
        {
            Text = "Cantidad";
            Size = new Size(250, 192);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            Label lbl = new Label { Text = "Ingrese la cantidad:", Location = new Point(20, 20), AutoSize = true };

            nudCantidad = new NumericUpDown
            {
                Location = new Point(20, 45),
                Width = 190,
                Minimum = 1,
                Maximum = 1000,
                Value = 1
            };

            Button btnAceptar = new Button
            {
                Text = "Aceptar",
                Location = new Point(110, 80),
                Width = 100,
                Height = 40,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAceptar.FlatAppearance.BorderSize = 0;

            btnAceptar.Click += (s, e) => { CantidadSeleccionada = (int)nudCantidad.Value; };

            Controls.Add(lbl);
            Controls.Add(nudCantidad);
            Controls.Add(btnAceptar);

            AcceptButton = btnAceptar;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            nudCantidad.Select();
            nudCantidad.Select(0, nudCantidad.Value.ToString().Length);
        }
    }
}
