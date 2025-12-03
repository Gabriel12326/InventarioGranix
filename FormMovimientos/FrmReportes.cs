using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FormMovimientos.clases;

namespace FormMovimientos
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        // ============================================
        //      EVENTO LOAD DEL FORMULARIO
        // ============================================
        private void FrmReportes_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            CargarCategorias();
            MostrarTodosLosProductos();
        }

        // ============================================
        //      CONFIGURAR DATAGRIDVIEW
        // ============================================
        private void ConfigurarDataGridView()
        {
            // Limpiar columnas existentes
            dgvReportes.Columns.Clear();

            // Configurar propiedades
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.ReadOnly = true;
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.MultiSelect = false;
            dgvReportes.RowHeadersVisible = false;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvReportes.BackgroundColor = System.Drawing.Color.White;

            // Agregar columnas
            dgvReportes.Columns.Add("Codigo", "Código");
            dgvReportes.Columns.Add("Nombre", "Nombre del Producto");
            dgvReportes.Columns.Add("Categoria", "Categoría");
            dgvReportes.Columns.Add("Precio", "Precio Unitario");
            dgvReportes.Columns.Add("Stock", "Stock");
            dgvReportes.Columns.Add("ValorTotal", "Valor Total");

            // Ajustar anchos de columnas
            dgvReportes.Columns["Codigo"].Width = 100;
            dgvReportes.Columns["Nombre"].Width = 220;
            dgvReportes.Columns["Categoria"].Width = 130;
            dgvReportes.Columns["Precio"].Width = 110;
            dgvReportes.Columns["Stock"].Width = 80;
            dgvReportes.Columns["ValorTotal"].Width = 110;

            // Centrar el texto de algunas columnas
            dgvReportes.Columns["Codigo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReportes.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReportes.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvReportes.Columns["ValorTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        // ============================================
        //      CARGAR CATEGORÍAS EN EL COMBOBOX
        // ============================================
        private void CargarCategorias()
        {
            cmbCategoriaFiltro.Items.Clear();
            cmbCategoriaFiltro.Items.Add("-- Todas las categorías --");

            // Obtener categorías únicas de los productos
            var categorias = DataStore.Productos
                .Select(p => p.Categoria)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c);

            foreach (var categoria in categorias)
            {
                cmbCategoriaFiltro.Items.Add(categoria);
            }

            // Seleccionar la primera opción por defecto
            if (cmbCategoriaFiltro.Items.Count > 0)
            {
                cmbCategoriaFiltro.SelectedIndex = 0;
            }
        }

        // ============================================
        //      BOTÓN "MOSTRAR TODO"
        // ============================================
        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            MostrarTodosLosProductos();
        }

        private void MostrarTodosLosProductos()
        {
            dgvReportes.Rows.Clear();

            if (DataStore.Productos.Count == 0)
            {
                MessageBox.Show(
                    "No hay productos registrados en el sistema.\n\n" +
                    "Por favor, agregue productos primero desde el módulo de 'Gestión de Productos'.",
                    "Sin datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            decimal valorTotalInventario = 0;
            int stockTotalInventario = 0;

            foreach (var producto in DataStore.Productos.OrderBy(p => p.Codigo))
            {
                decimal valorTotal = producto.Precio * producto.Stock;
                valorTotalInventario += valorTotal;
                stockTotalInventario += producto.Stock;

                dgvReportes.Rows.Add(
                    producto.Codigo,
                    producto.Nombre,
                    producto.Categoria,
                    producto.Precio.ToString("C2"),  // Formato moneda ($XX,XXX.XX)
                    producto.Stock.ToString(),
                    valorTotal.ToString("C2")
                );
            }

            // Limpiar filtros
            txtNombreFiltro.Clear();
            cmbCategoriaFiltro.SelectedIndex = 0;

            MessageBox.Show(
                $"✓ Reporte generado exitosamente\n\n" +
                $"Total de productos: {DataStore.Productos.Count}\n" +
                $"Stock total: {stockTotalInventario:N0} unidades\n" +
                $"Valor total del inventario: {valorTotalInventario:C2}",
                "Reporte Completo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ============================================
        //      BOTÓN "FILTRAR"
        // ============================================
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarProductos();
        }

        private void FiltrarProductos()
        {
            dgvReportes.Rows.Clear();

            // Obtener valores de los filtros
            string categoriaSeleccionada = cmbCategoriaFiltro.SelectedItem?.ToString() ?? "";
            string nombreBusqueda = txtNombreFiltro.Text.Trim().ToLower();

            // Si no hay filtros aplicados, mostrar todo
            if ((string.IsNullOrEmpty(categoriaSeleccionada) || categoriaSeleccionada.StartsWith("--")) &&
                string.IsNullOrEmpty(nombreBusqueda))
            {
                MessageBox.Show(
                    "No ha aplicado ningún filtro.\n\n" +
                    "Por favor, seleccione una categoría o escriba un nombre para buscar.",
                    "Sin filtros",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Iniciar con todos los productos
            var productosFiltrados = DataStore.Productos.AsEnumerable();

            // Filtrar por categoría
            if (!string.IsNullOrEmpty(categoriaSeleccionada) && !categoriaSeleccionada.StartsWith("--"))
            {
                productosFiltrados = productosFiltrados.Where(p =>
                    p.Categoria.Equals(categoriaSeleccionada, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrar por nombre o código
            if (!string.IsNullOrEmpty(nombreBusqueda))
            {
                productosFiltrados = productosFiltrados.Where(p =>
                    p.Nombre.ToLower().Contains(nombreBusqueda) ||
                    p.Codigo.ToLower().Contains(nombreBusqueda)
                );
            }

            var resultados = productosFiltrados.OrderBy(p => p.Codigo).ToList();

            // Mostrar resultados
            if (resultados.Count == 0)
            {
                MessageBox.Show(
                    "No se encontraron productos con los filtros aplicados.\n\n" +
                    "Intente con otros criterios de búsqueda.",
                    "Sin resultados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal valorTotal = 0;
            int stockTotal = 0;

            foreach (var producto in resultados)
            {
                decimal valor = producto.Precio * producto.Stock;
                valorTotal += valor;
                stockTotal += producto.Stock;

                dgvReportes.Rows.Add(
                    producto.Codigo,
                    producto.Nombre,
                    producto.Categoria,
                    producto.Precio.ToString("C2"),
                    producto.Stock.ToString(),
                    valor.ToString("C2")
                );
            }

            // Construir mensaje con los filtros aplicados
            string mensajeFiltros = "Filtros aplicados:\n";
            if (!string.IsNullOrEmpty(categoriaSeleccionada) && !categoriaSeleccionada.StartsWith("--"))
            {
                mensajeFiltros += $"• Categoría: {categoriaSeleccionada}\n";
            }
            if (!string.IsNullOrEmpty(nombreBusqueda))
            {
                mensajeFiltros += $"• Búsqueda: '{txtNombreFiltro.Text}'\n";
            }

            MessageBox.Show(
                $"✓ Filtrado completado\n\n" +
                mensajeFiltros + "\n" +
                $"Productos encontrados: {resultados.Count}\n" +
                $"Stock total: {stockTotal:N0} unidades\n" +
                $"Valor total: {valorTotal:C2}",
                "Resultados del Filtro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ============================================
        //      EVENTO OPCIONAL: Enter para filtrar
        // ============================================
        private void txtNombreFiltro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir filtrar presionando Enter en el TextBox
            if (e.KeyChar == (char)Keys.Enter)
            {
                FiltrarProductos();
                e.Handled = true; // Evitar el "beep"
            }
        }

        // ============================================
        //      EVENTO OPCIONAL: Filtrar al cambiar categoría
        // ============================================
        private void cmbCategoriaFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Si quieres que filtre automáticamente al cambiar la categoría, descomenta esta línea:
            // FiltrarProductos();
        }
    }
}