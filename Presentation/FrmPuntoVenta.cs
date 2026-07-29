using SistemaStock.Api.Services;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmPuntoVenta : Form
    {
        private readonly VentaService _ventaService;
        private readonly ProductoService _productoService;
        private readonly IClienteRepository _clienteRepository;

        private BindingList<ItemCarrito> _carrito;

        public FrmPuntoVenta(VentaService ventaService, ProductoService productoService, IClienteRepository clienteRepository)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _ventaService = ventaService;
            _productoService = productoService;
            _clienteRepository = clienteRepository;

            _carrito = new BindingList<ItemCarrito>();
        }

        private void FrmPuntoVenta_Load(object sender, EventArgs e)
        {
            dgvCarrito.DataSource = _carrito;

            var clientes = _clienteRepository.ObtenerTodos().ToList();

            clientes.Insert(0, new Cliente { Id = 0, Nombre = "--Consumidor Final--" });

            cmbClientes.DataSource = clientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Id";

            var codigos = _productoService.ObtenerInventario().Select(p => p.Codigo).ToArray();

            var autocompletado = new AutoCompleteStringCollection();
            autocompletado.AddRange(codigos);

            txtCodigoProducto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtCodigoProducto.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCodigoProducto.AutoCompleteCustomSource = autocompletado;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigoProducto.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            var productos = _productoService.ObtenerInventario();
            var producto = productos.FirstOrDefault(p => p.Codigo == codigo);

            if (producto == null)
            {
                MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (producto.Cantidad <= 0)
            {
                MessageBox.Show("¡No hay stock de este producto!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var modal = new FrmCantidad())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    int cantidadDeseada = modal.CantidadSeleccionada;

                    var itemExistente = _carrito.FirstOrDefault(c => c.Codigo == producto.Codigo);
                    int cantidadEnCarrito = itemExistente != null ? itemExistente.Cantidad : 0;

                    if (producto.Cantidad < (cantidadEnCarrito + cantidadDeseada))
                    {
                        MessageBox.Show($"Stock insuficiente.\nStock disponible para agregar: {producto.Cantidad - cantidadEnCarrito}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (itemExistente != null)
                    {
                        itemExistente.Cantidad += cantidadDeseada;
                        _carrito.ResetBindings();
                    }
                    else
                    {
                        _carrito.Add(new ItemCarrito
                        {
                            Codigo = producto.Codigo,
                            Titulo = producto.Titulo,
                            Cantidad = cantidadDeseada,
                            PrecioUnitario = producto.Precio
                        });
                    }

                    ActualizarTotal();
                }
            }

            txtCodigoProducto.Clear();
            txtCodigoProducto.Focus();
        }

        private void ActualizarTotal()
        {
            decimal total = _carrito.Sum(c => c.Subtotal);
            lblTotal.Text = $"Total: ${total:N2}";
        }

        private void btnPendiente_Click(object sender, EventArgs e)
        {
            ProcesarVenta(EstadoVenta.Pendiente);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            ProcesarVenta(EstadoVenta.Confirmada);
        }

        private void ProcesarVenta(EstadoVenta estado)
        {
            if (!_carrito.Any())
            {
                MessageBox.Show("El carrito está vacío.", "Aviso");
                return;
            }

            int idClienteSeleccionado = (int)cmbClientes.SelectedValue;
            if (estado == EstadoVenta.Pendiente && idClienteSeleccionado == 0)
            {
                MessageBox.Show("Para venta pendiente, debes seleccionar un cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevaVenta = new Venta
            {
                ClienteId = idClienteSeleccionado == 0 ? (int?)null : idClienteSeleccionado,
                Estado = estado,
                Fecha = DateTime.Now,
                Total = _carrito.Sum(c => c.Subtotal)
            };

            var detalles = _carrito.Select(c => new VentaDetalle
            {
                ProductoCodigo = c.Codigo,
                Cantidad = c.Cantidad,
                PrecioUnidad = c.PrecioUnitario
            }).ToList();

            _ventaService.RegistrarNuevaVenta(nuevaVenta, detalles);

            MessageBox.Show($"Venta registrada exitosamente como: {estado}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _carrito.Clear();
            ActualizarTotal();
            cmbClientes.SelectedIndex = 0;
            txtCodigoProducto.Focus();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow == null) return;

            string codigoSeleccionado = dgvCarrito.CurrentRow.Cells["Codigo"].Value.ToString();

            var item = _carrito.FirstOrDefault(c => c.Codigo == codigoSeleccionado);
            if (item != null)
            {
                _carrito.Remove(item);
                ActualizarTotal();
            }
        }
    }

    public class ItemCarrito
    {
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}