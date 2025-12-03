using System;
using System.Windows.Forms;

namespace FormMovimientos
{
    public partial class FrmMovimientos : Form
    {
        public FrmMovimientos()
        {
            InitializeComponent();
        }

        // Evento Load del formulario
        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            // Aquí cargarás los productos al iniciar el formulario
            CargarProductos();
        }

        // Método para cargar productos en el ComboBox
        private void CargarProductos()
        {
            cmbProducto.Items.Clear();

            // Ejemplo temporal (luego conectarás con ProductRepository)
            cmbProducto.Items.Add("lapiz");
            cmbProducto.Items.Add("cuaderno");
            cmbProducto.Items.Add("Galletas");

            if (cmbProducto.Items.Count > 0)
                cmbProducto.SelectedIndex = 0;
        }

        // Botón Registrar Movimiento
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un producto.", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string producto = cmbProducto.SelectedItem.ToString();
            int cantidad = (int)nudCantidad.Value;
            bool entrada = rbEntrada.Checked;

            MessageBox.Show(
                $"Movimiento Registrado\n\n" +
                $"Producto: {producto}\n" +
                $"Tipo: {(entrada ? "Entrada" : "Salida")}\n" +
                $"Cantidad: {cantidad}",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Resetear controles
            rbEntrada.Checked = false;
            rbSalida.Checked = false;
            nudCantidad.Value = 1;
            cmbProducto.SelectedIndex = 0;
        }
    }
}