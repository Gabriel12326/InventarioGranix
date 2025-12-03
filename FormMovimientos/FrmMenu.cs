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
    public partial class FrmMenu : Form
    {
        // Formulario actualmente abierto
        private Form formularioActual = null;

        public FrmMenu()
        {
            InitializeComponent();
        }
        private void AbrirFormularioEnPanel(Form formulario)
        {
            // Cerrar el formulario anterior si existe
            if (formularioActual != null)
            {
                formularioActual.Close();
                formularioActual.Dispose();
            }

            // Configurar el nuevo formulario
            formularioActual = formulario;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.AutoScroll = true;

            // Limpiar el panel
            panelContenedor.Controls.Clear();

            // Configurar el panel para scroll si es necesario
            panelContenedor.AutoScroll = true;

            // Agregar el formulario al panel
            panelContenedor.Controls.Add(formulario);
            panelContenedor.Tag = formulario;

            // Mostrar y ajustar
            formulario.Show();
            formulario.Refresh();
        
        
        }

        // ============================================
        //      BOTÓN INICIO
        // ============================================
        private void button1_Click(object sender, EventArgs e)
        {
            // Cerrar cualquier formulario abierto
            if (formularioActual != null)
            {
                formularioActual.Close();
                formularioActual = null;
            }

            // Limpiar el panel
            panelContenedor.Controls.Clear();

            // Opcional: Mostrar un mensaje de bienvenida
            MessageBox.Show(
                "Bienvenido al Sistema de Inventario\n\n" +
                "Seleccione una opción del menú lateral.",
                "Inicio",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ============================================
        //      BOTÓN PRODUCTOS
        // ============================================
        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmProductos());
        }

        // ============================================
        //      BOTÓN MOVIMIENTO
        // ============================================
        private void button3_Click_1(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmMovimientos());
        }

        // ============================================
        //      BOTÓN REPORTES
        // ============================================
        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmReportes());
        }

        // ============================================
        //      BOTÓN SALIR
        // ============================================
        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea salir del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ============================================
        //      EVENTO LOAD DEL FORMULARIO
        // ============================================
        private void FrmMenu_Load(object sender, EventArgs e)
        {
            // Configuración inicial si es necesario
        }

        // ============================================
        //      CLICK EN EL LOGO/PICTUREBOX3 (INICIO)
        // ============================================
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Al hacer clic en el logo, ejecutar la misma función que el botón Inicio
            button1_Click(sender, e);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        // ============================================
        //      BOTÓN PERFILES - AGREGA ESTE MÉTODO
        // ============================================
        private void button6_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmPerfiles());
        }
    }
}