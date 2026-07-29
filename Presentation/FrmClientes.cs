using SistemaStock.Api.Services;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmClientes : Form
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly CuentaCorrienteService _cuentaCorrienteService;

        private int _clienteIdSeleccionado = 0;

        public FrmClientes(IClienteRepository clienteRepository, CuentaCorrienteService cuentaCorrienteService)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _clienteRepository = clienteRepository;
            _cuentaCorrienteService = cuentaCorrienteService;
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            cmbMetodoPago.Items.Add("Efectivo");
            cmbMetodoPago.Items.Add("Transferencia");
            cmbMetodoPago.SelectedIndex = 0;

            CargarClientes();
            BloquearPanelPago(true);
        }

        private void CargarClientes()
        {
            var clientes = _clienteRepository.ObtenerTodos().ToList();

            var listaParaGrilla = clientes.Select(c => new
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Telefono = c.Telefono,
                Observaciones = c.Observaciones,
                Deuda = $"${_cuentaCorrienteService.CalcularDeudaCliente(c.Id):N2}"
            }).ToList();

            dgvClientes.DataSource = listaParaGrilla;

            if (dgvClientes.Columns.Count > 0)
            {
                if (dgvClientes.Columns.Contains("Id")) dgvClientes.Columns["Id"].Visible = false;

                if (dgvClientes.Columns.Contains("Nombre")) dgvClientes.Columns["Nombre"].Width = 150;
            }
        }

        private void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevoCliente = new Cliente
            {
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim()
            };

            _clienteRepository.Agregar(nuevoCliente);
            txtNombre.Clear();
            txtTelefono.Clear();
            txtObservaciones.Clear();
            txtNombre.Focus();

            CargarClientes();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _clienteIdSeleccionado = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["Id"].Value);
            string nombreCliente = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();

            lblNombreSeleccionado.Text = $"{nombreCliente}";

            ActualizarDeuda();
            BloquearPanelPago(false);
        }

        private void ActualizarDeuda()
        {
            if (_clienteIdSeleccionado == 0) return;

            decimal deuda = _cuentaCorrienteService.CalcularDeudaCliente(_clienteIdSeleccionado);
            lblDeuda.Text = $"Deuda Total: ${deuda:N2}";

            btnRegistrarPago.Enabled = deuda > 0;
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0) return;

            if (!decimal.TryParse(txtMontoPago.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido a pagar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string metodo = cmbMetodoPago.SelectedItem.ToString();

            _cuentaCorrienteService.RegistrarPago(monto, metodo, _clienteIdSeleccionado);

            MessageBox.Show("Pago registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtMontoPago.Clear();

            CargarClientes();
            ActualizarDeuda();
        }

        private void BloquearPanelPago(bool bloquear)
        {
            pnlPago.Enabled = !bloquear;
            if (bloquear)
            {
                lblNombreSeleccionado.Text = "Seleccione un cliente de la lista";
                lblDeuda.Text = "Deuda Total: $0.00";
                _clienteIdSeleccionado = 0;
            }
        }

    }
}
