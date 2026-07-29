using SistemaStock.Api.Services;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmCaja : Form
    {
        private readonly CuentaCorrienteService _cuentaCorrienteService;
        private readonly ProductoService _productoService;
        private readonly IPagoRepository _pagoRepository;
        private readonly IClienteRepository _clienteRepository;

        public FrmCaja(CuentaCorrienteService cuentaCorrienteService, ProductoService productoService, IPagoRepository pagoRepository, IClienteRepository clienteRepository)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _cuentaCorrienteService = cuentaCorrienteService;
            _productoService = productoService;
            _pagoRepository = pagoRepository;
            _clienteRepository = clienteRepository;
        }

        private void FrmCaja_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;

            CargarMovimientos();
            CargarMetricasHistoricas();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void CargarMovimientos()
        {
            DateTime fechaSeleccionada = dtpFecha.Value.Date;

            var ingresos = _cuentaCorrienteService.ObtenerIngresosPorFecha(fechaSeleccionada).ToList();

            var listaParaGrilla = ingresos.Select(p => new
            {
                Hora = p.Fecha.ToString("HH:mm"),
                Origen = p.ClienteId == null ? "Venta Directa" : $"Pago de Deuda ({_clienteRepository.ObtenerPorId(Convert.ToInt32(p.ClienteId))?.Nombre ?? "Cliente Desconocido"})",
                Metodo = p.Metodo,
                Monto = $"${p.Monto:N2}"
            }).ToList();

            dgvMovimientos.DataSource = listaParaGrilla;

            if (dgvMovimientos.Columns.Count > 0)
            {
                dgvMovimientos.Columns["Origen"].Width = 250;
                dgvMovimientos.Columns["Metodo"].Width = 150;
            }

            decimal totalEfectivo = ingresos.Where(p => p.Metodo == "Efectivo").Sum(p => p.Monto);
            decimal totalTransferencia = ingresos.Where(p => p.Metodo == "Transferencia").Sum(p => p.Monto);
            decimal totalGeneral = totalEfectivo + totalTransferencia;

            lblTotalEfectivo.Text = $"Efectivo en Caja: ${totalEfectivo:N2}";
            lblTotalTransferencia.Text = $"Transferencias: ${totalTransferencia:N2}";
            lblTotalGeneral.Text = $"TOTAL DEL DÍA: ${totalGeneral:N2}";
        }

        private void CargarMetricasHistoricas()
        {
            var productos = _productoService.ObtenerInventario().ToList();
            var todosLosPagos = _pagoRepository.ObtenerTodos().ToList();

            decimal capitalInmovilizado = productos.Sum(p => p.Cantidad * p.PrecioCosto);

            decimal valorDeVentaStock = productos.Sum(p => p.Cantidad * p.Precio);

            decimal ingresosTotales = todosLosPagos.Sum(p => p.Monto);

            lblCapital.Text = $"${capitalInmovilizado:N2}";
            lblValorVenta.Text = $"${valorDeVentaStock:N2}";
            lblIngresos.Text = $"${ingresosTotales:N2}";
        }
    }
}