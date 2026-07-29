using System.Drawing;
using System.Windows.Forms;

namespace Presentation
{
    public static class TemaVisual
    {
        public static void AplicarTema(Form formulario)
        {
            formulario.BackColor = Color.White;

            formulario.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            foreach (Control control in formulario.Controls)
            {
                EstilizarControl(control);
            }
        }

        private static void EstilizarControl(Control control)
        {
            if (control is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(41, 128, 185);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = Color.FromArgb(245, 245, 245);
                dgv.BorderStyle = BorderStyle.None;

                dgv.GridColor = Color.FromArgb(224, 224, 224);

                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

                dgv.DefaultCellStyle.BackColor = Color.White;

                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(189, 195, 199);
                dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            else if (control is Label lbl)
            {
                if (lbl.Tag?.ToString() == "Metrica")
                {
                    lbl.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(39, 174, 96); 
                }
            }
            else if (control.HasChildren)
            {
                foreach (Control hijo in control.Controls)
                {
                    EstilizarControl(hijo);
                }
            }
        }
    }
}
