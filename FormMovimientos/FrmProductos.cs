using System;
using System.Windows.Forms;

namespace FormMovimientos
{
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        // ============================================
        //      EVENTO LOAD
        // ============================================
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            // Configurar el DataGridView
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
        }

        // ============================================
        //      BOTÓN GUARDAR (Nombre corregido)
        // ============================================
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Por favor, ingrese el código del producto.", "Campo Requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del producto.", "Campo Requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            // Validar precio (opcional pero recomendado)
            if (!string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
                {
                    MessageBox.Show("Por favor, ingrese un precio válido.", "Precio Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }
            }

            // Validar stock (opcional pero recomendado)
            if (!string.IsNullOrWhiteSpace(txtStock.Text))
            {
                int stock;
                if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
                {
                    MessageBox.Show("Por favor, ingrese un stock válido.", "Stock Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStock.Focus();
                    return;
                }
            }

            // Verificar si el código ya existe
            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (fila.Cells[0].Value != null && fila.Cells[0].Value.ToString() == txtCodigo.Text.Trim())
                {
                    MessageBox.Show("Ya existe un producto con este código.", "Código Duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigo.Focus();
                    return;
                }
            }

            // Agregar el producto al DataGridView
            dgvProductos.Rows.Add(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                cmbCategoria.Text.Trim(),
                txtPrecio.Text.Trim(),
                txtStock.Text.Trim()
            );

            MessageBox.Show("Producto guardado exitosamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar las cajas después de guardar
            LimpiarCampos();
        }

        // ============================================
        //      BOTÓN EDITAR (Nombre corregido)
        // ============================================
        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un producto para editar.", "No hay selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar campos
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, complete los campos obligatorios.", "Campos Requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar precio si hay valor
            if (!string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
                {
                    MessageBox.Show("Por favor, ingrese un precio válido.", "Precio Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Validar stock si hay valor
            if (!string.IsNullOrWhiteSpace(txtStock.Text))
            {
                int stock;
                if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
                {
                    MessageBox.Show("Por favor, ingrese un stock válido.", "Stock Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Verificar código duplicado (excepto la fila actual)
            string codigoOriginal = dgvProductos.CurrentRow.Cells[0].Value?.ToString() ?? "";
            if (txtCodigo.Text.Trim() != codigoOriginal)
            {
                foreach (DataGridViewRow fila in dgvProductos.Rows)
                {
                    if (fila.Index != dgvProductos.CurrentRow.Index &&
                        fila.Cells[0].Value != null &&
                        fila.Cells[0].Value.ToString() == txtCodigo.Text.Trim())
                    {
                        MessageBox.Show("Ya existe un producto con este código.", "Código Duplicado",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // Actualizar los valores en el grid
            dgvProductos.CurrentRow.Cells[0].Value = txtCodigo.Text.Trim();
            dgvProductos.CurrentRow.Cells[1].Value = txtNombre.Text.Trim();
            dgvProductos.CurrentRow.Cells[2].Value = cmbCategoria.Text.Trim();
            dgvProductos.CurrentRow.Cells[3].Value = txtPrecio.Text.Trim();
            dgvProductos.CurrentRow.Cells[4].Value = txtStock.Text.Trim();

            MessageBox.Show("Producto actualizado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
        }

        // ============================================
        //      BOTÓN ELIMINAR
        // ============================================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un producto para eliminar.", "No hay selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el nombre del producto para el mensaje
            string nombreProducto = dgvProductos.CurrentRow.Cells[1].Value?.ToString() ?? "este producto";

            // Confirmar eliminación
            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar '{nombreProducto}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                dgvProductos.Rows.Remove(dgvProductos.CurrentRow);
                MessageBox.Show("Producto eliminado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
        }

        // ============================================
        //      EVENTO CELLCLICK - Cargar datos al hacer clic
        // ============================================
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar error al hacer clic en encabezado (-1)
            if (e.RowIndex >= 0 && e.RowIndex < dgvProductos.Rows.Count)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

                // Pasar los datos del grid a las cajas
                txtCodigo.Text = fila.Cells[0].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells[1].Value?.ToString() ?? "";
                cmbCategoria.Text = fila.Cells[2].Value?.ToString() ?? "";
                txtPrecio.Text = fila.Cells[3].Value?.ToString() ?? "";
                txtStock.Text = fila.Cells[4].Value?.ToString() ?? "";
            }
        }

        // ============================================
        //      MÉTODO AUXILIAR - Limpiar campos
        // ============================================
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            cmbCategoria.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtCodigo.Focus();
            dgvProductos.ClearSelection();
        }

        // ============================================
        //      EVENTOS DEL DESIGNER
        // ============================================
        private void FrmProductos_Activated(object sender, EventArgs e)
        {
            dgvProductos.Invalidate();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }
    }
}