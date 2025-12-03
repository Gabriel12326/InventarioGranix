using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormMovimientos
{
    public partial class FrmPerfiles : Form
    {
        public FrmPerfiles()
        {
            InitializeComponent();

            // Cargar items en los ComboBox al iniciar
            CargarComboBoxes();
        }

        // ============================================
        //      CARGAR ITEMS EN LOS COMBOBOX
        // ============================================
        private void CargarComboBoxes()
        {
            // ComboBox de Filtro (Panel Superior)
            cmbFiltroRol.Items.Clear();
            cmbFiltroRol.Items.Add("-- Todos --");
            cmbFiltroRol.Items.Add("Administrador");
            cmbFiltroRol.Items.Add("Almacén");
            cmbFiltroRol.Items.Add("Auditor");
            cmbFiltroRol.SelectedIndex = 0; // Seleccionar el primero por defecto

            // ComboBox de Rol (Panel de Registro)
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Almacén");
            cmbRol.Items.Add("Auditor");
            cmbRol.SelectedIndex = 0; // Seleccionar "Administrador" por defecto
        }

        private void cmbFiltroRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lógica para cuando cambie la selección del filtro
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lógica para cuando se haga clic en una celda del DataGridView
        }
    }
}