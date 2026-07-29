using SistemaStock.Api.Services;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmVentas : Form
    {
        private readonly VentaService _ventaService;
        private readonly IClienteRepository _clienteRepository;
        private readonly ProductoService _productoService;
        private Venta _ventaSeleccionada;

        public FrmVentas(VentaService ventaService, IClienteRepository clienteRepository, ProductoService productoService)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _ventaService = ventaService;
            _clienteRepository = clienteRepository;
            _productoService = productoService;
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            cmbFiltroEstado.Items.Add("Todas");
            cmbFiltroEstado.Items.Add(EstadoVenta.Pendiente);
            cmbFiltroEstado.Items.Add(EstadoVenta.Confirmada);
            cmbFiltroEstado.SelectedIndex = 1;

            var clientes = _clienteRepository.ObtenerTodos().ToList();
            clientes.Insert(0, new Cliente { Id = 0, Nombre = "Todos los clientes" });

            cmbFiltroCliente.DataSource = clientes;
            cmbFiltroCliente.DisplayMember = "Nombre";
            cmbFiltroCliente.ValueMember = "Id";

            CargarVentas();
            DeshabilitarAcciones();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void CargarVentas()
        {
            object estadoSeleccionado = cmbFiltroEstado.SelectedItem;
            int clienteSeleccionado = (int)cmbFiltroCliente.SelectedValue;

            var ventas = estadoSeleccionado.ToString() == "Todas"
                ? _ventaService.ObtenerTodasLasVentas().ToList()
                : _ventaService.ObtenerVentasPorEstado((EstadoVenta)estadoSeleccionado).ToList();

            if (clienteSeleccionado != 0)
            {
                ventas = ventas.Where(v => v.ClienteId == clienteSeleccionado).ToList();
            }

            var clientes = _clienteRepository.ObtenerTodos().ToList();

            var listaParaGrilla = ventas.Select(v =>
            {
                var cliente = clientes.FirstOrDefault(c => c.Id == v.ClienteId);

                var ventaCompleta = _ventaService.ObtenerVentaPorId(v.Id);
                int cantidadPrendas = ventaCompleta?.Detalles?.Sum(d => d.Cantidad) ?? 0;

                return new
                {
                    Id = v.Id,
                    Fecha = v.Fecha.ToString("dd/MM/yy HH:mm"),
                    Cliente = cliente != null ? cliente.Nombre : "Consumidor Final",
                    Prendas = cantidadPrendas,
                    Total = $"${v.Total:N2}",
                    Estado = v.Estado.ToString()
                };
            }).ToList();

            dgvVentas.DataSource = listaParaGrilla;

            if (dgvVentas.Columns.Count > 0)
            {
                dgvVentas.Columns["Cliente"].Width = 150;
            }
        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int ventaId = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["Id"].Value);
            _ventaSeleccionada = _ventaService.ObtenerVentaPorId(ventaId);

            if (_ventaSeleccionada != null)
            {
                var productos = _productoService.ObtenerInventario().ToList();

                var detallesEnriquecidos = _ventaSeleccionada.Detalles.Select(d =>
                {
                    var prod = productos.FirstOrDefault(p => p.Codigo == d.ProductoCodigo);
                    return new
                    {
                        Id = d.Id,
                        Codigo = d.ProductoCodigo,
                        Producto = prod != null ? prod.Titulo : "Desconocido",
                        Talle = prod != null ? prod.Talle : "-",
                        Cantidad = d.Cantidad,
                        PrecioDb = d.PrecioUnidad,
                        Precio = $"${d.PrecioUnidad:N2}",
                        Subtotal = $"${(d.Cantidad * d.PrecioUnidad):N2}"
                    };
                }).ToList();

                dgvDetalles.DataSource = detallesEnriquecidos;

                if (dgvDetalles.Columns.Contains("Id")) dgvDetalles.Columns["Id"].Visible = false;
                if (dgvDetalles.Columns.Contains("PrecioDb")) dgvDetalles.Columns["PrecioDb"].Visible = false;

                if (dgvDetalles.Columns.Contains("Producto")) dgvDetalles.Columns["Producto"].Width = 150;

                if (_ventaSeleccionada.Estado == EstadoVenta.Pendiente)
                {
                    btnDevolver.Enabled = true;
                    btnConfirmar.Enabled = true;
                }
                else
                {
                    DeshabilitarAcciones();
                }
            }
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una prenda de la grilla de detalles para devolver.", "Aviso");
                return;
            }

            int detalleId = Convert.ToInt32(dgvDetalles.CurrentRow.Cells["Id"].Value);
            string codigoProd = dgvDetalles.CurrentRow.Cells["Codigo"].Value.ToString();
            int cantidadOriginalVendida = Convert.ToInt32(dgvDetalles.CurrentRow.Cells["Cantidad"].Value);
            decimal precio = Convert.ToDecimal(dgvDetalles.CurrentRow.Cells["PrecioDb"].Value);

            using (var modal = new FrmCantidad())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    int cantidadADevolver = modal.CantidadSeleccionada;

                    if (cantidadADevolver > cantidadOriginalVendida)
                    {
                        MessageBox.Show($"No puede devolver más prendas de las que compró. (Compró: {cantidadOriginalVendida})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var confirmacion = MessageBox.Show($"¿Desea registrar la devolución de {cantidadADevolver}x {codigoProd} al stock?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmacion == DialogResult.Yes)
                    {
                        _ventaService.DevolverPrenda(_ventaSeleccionada.Id, detalleId, codigoProd, cantidadADevolver, precio);

                        MessageBox.Show("Prenda devuelta y stock restaurado.", "Éxito");

                        CargarVentas();
                        dgvDetalles.DataSource = null;
                        DeshabilitarAcciones();
                    }
                }
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            var confirmacion = MessageBox.Show("¿El cliente se queda con el resto de las prendas? La venta pasará a Confirmada.", "Cerrar Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                _ventaService.ConfirmarVenta(_ventaSeleccionada.Id);
                MessageBox.Show("Venta confirmada.", "Éxito");

                CargarVentas();
                dgvDetalles.DataSource = null;
                DeshabilitarAcciones();
            }
        }

        private void DeshabilitarAcciones()
        {
            btnDevolver.Enabled = false;
            btnConfirmar.Enabled = false;
        }

        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            if (_ventaSeleccionada == null) return;

            var confirmacion = MessageBox.Show(
                "¿Está seguro que desea cancelar TODA la venta? Los artículos volverán al stock y el registro se eliminará.",
                "Cancelar Venta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                _ventaService.CancelarVenta(_ventaSeleccionada.Id);
                MessageBox.Show("Venta cancelada y stock restaurado.", "Éxito");

                CargarVentas();
                dgvDetalles.DataSource = null;
                DeshabilitarAcciones();
            }
        }
    }
}
