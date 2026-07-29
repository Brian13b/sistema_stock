using Microsoft.Extensions.DependencyInjection;

namespace Presentation
{
    public partial class FrmPrincipal : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private Form _formularioActivo = null;

        public FrmPrincipal(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _serviceProvider = serviceProvider;
        }

        private void AbrirFormularioEnPanel<T>() where T : Form
        {
            if (_formularioActivo != null)
            {
                _formularioActivo.Close();
            }
            
            var formulario = _serviceProvider.GetRequiredService<T>();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None; 
            formulario.Dock = DockStyle.Fill; 

            _formularioActivo = formulario;
            pnlContenedor.Controls.Add(formulario);
            pnlContenedor.Tag = formulario;

            formulario.Show();
        }

        private void btnPuntoVenta_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel<FrmPuntoVenta>();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel<FrmStock>();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel<FrmVentas>();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel<FrmClientes>();
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel<FrmCaja>();
        }
    }
}
