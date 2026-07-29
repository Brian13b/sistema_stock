using SistemaStock.Api.Services;
using SistemaStock.Domain.Entities;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FrmStock : Form
    {
        private readonly ProductoService _productoService;

        public FrmStock(ProductoService productoService)
        {
            InitializeComponent();
            TemaVisual.AplicarTema(this);
            _productoService = productoService;
        }
        private void FrmStock_Load(object sender, EventArgs e)
        {
            CargarInventario();
        }

        private void CargarInventario()
        {
            var productos = _productoService.ObtenerInventario().ToList();
            dgvStock.DataSource = productos;

            if (dgvStock.Columns.Count > 0)
            {
                dgvStock.Columns["Descripcion"].Width = 150;
                dgvStock.Columns["Titulo"].Width = 100;

                if (dgvStock.Columns.Contains("Precio"))
                    dgvStock.Columns["Precio"].DefaultCellStyle.Format = "C2";

                if (dgvStock.Columns.Contains("PrecioCosto"))
                    dgvStock.Columns["PrecioCosto"].DefaultCellStyle.Format = "C2";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El Código y el Título son obligatorios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || !int.TryParse(txtCantidad.Text, out int cantidad) || !decimal.TryParse(txtPrecioCosto.Text, out decimal precioCosto))
            {
                MessageBox.Show("El precio, la cantidad o el precio de costo son inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var producto = new Producto
            {
                Codigo = txtCodigo.Text.Trim(),
                Titulo = txtTitulo.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Talle = txtTalle.Text.Trim(),
                Color = txtColor.Text.Trim(),
                PrecioCosto = precioCosto,
                Precio = precio,
                Cantidad = cantidad
            };

            try
            {
                if (txtCodigo.Enabled)
                {
                    _productoService.AgregarNuevoProducto(producto);
                    MessageBox.Show("Producto guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _productoService.ModificarProducto(producto);
                    MessageBox.Show("Producto modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarInventario();
                btnLimpiar.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la base de datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvStock.Rows[e.RowIndex];

            txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
            txtTitulo.Text = fila.Cells["Titulo"].Value?.ToString();
            txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
            txtTalle.Text = fila.Cells["Talle"].Value?.ToString();
            txtColor.Text = fila.Cells["Color"].Value?.ToString();
            txtPrecioCosto.Text = fila.Cells["PrecioCosto"].Value?.ToString();
            txtPrecio.Text = fila.Cells["Precio"].Value?.ToString();
            txtCantidad.Text = fila.Cells["Cantidad"].Value?.ToString();

            txtCodigo.Enabled = false;
            btnAgregar.Text = "Modificar Producto";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtTalle.Clear();
            txtColor.Clear();
            txtPrecioCosto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();

            txtCodigo.Enabled = true;
            btnAgregar.Text = "Guardar Producto";
            txtCodigo.Focus();
        }
    }
}