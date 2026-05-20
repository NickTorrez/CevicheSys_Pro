using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CevicheSys_Pro.DataProcess; // Donde están tus capas de negocio
using CevicheSys_Pro.Domain;      // Para manejar el objeto Ingredient
using CevicheSys_Pro.Data;
using CevicheSys_Pro;

namespace CevicheSys_Pro.UI.Catalogs
{
    public partial class FrmInventory : Form
    {
        private InventoryBusiness _inventoryB;
        public FrmInventory(InventoryBusiness inventoryBusiness)
        {
            InitializeComponent();
            _inventoryB = inventoryBusiness;
            ConfigurarFormulario();
            this.Text = "Inventario";
        }

        private void FrmInventory_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
        }

        private void ConfigurarFormulario()
        {
            // Llenar ComboBox de Categorías
            cmbTipo.Items.Clear();
            cmbTipo.Items.AddRange(new string[] { "Mariscos", "Vegetales", "Especias", "Bebidas", "Desechables" });
            cmbTipo.SelectedIndex = 0;

            // Llenar ComboBox de Unidades
            cmbUnidad.Items.Clear();
            cmbUnidad.Items.AddRange(new string[] { "Libras", "Onzas", "Unidades", "Gramos", "Litros" });
            cmbUnidad.SelectedIndex = 0;

            // Estilizar el DataGridView[cite: 1]
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.ReadOnly = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validaciones de Interfaz
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre del insumo es obligatorio para la Cevichería.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                // 1. Creamos el objeto con TODA la información de la interfaz
                Ingredient nuevoInsumo = new Ingredient
                {
                    Id = new Random().Next(1, 10000), // Genera ID único
                    Name = txtNombre.Text.Trim(),
                    Category = cmbTipo.SelectedItem.ToString(),
                    Unit = cmbUnidad.SelectedItem.ToString(),
                    Stock = (int)numStock.Value,
                    Price = (double)numPrecio.Value,
                    MinStock = (int)numMinimo.Value
                };

                // 2. Enviamos el objeto completo a la capa de negocio
                _inventoryB.SaveIngredient(nuevoInsumo);

                MessageBox.Show("Insumo registrado y stock actualizado en inventory.json correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarControles();
                ActualizarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar el inventario: {ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
        }

        private void LimpiarControles()
        {
            txtNombre.Clear();
            numStock.Value = 0;
            numMinimo.Value = 3; // Valor por defecto para alertas[cite: 1]
            numPrecio.Value = 0;
            cmbTipo.SelectedIndex = 0;
            cmbUnidad.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void ActualizarTabla()
        {
            try
            {
                // Refrescamos la fuente de datos desde el archivo JSON a través del Business[cite: 1]
                // Usamos GetLowStockAlerts con un umbral alto para ver todos, o un método GetAll si lo tienes
                dgvInventario.DataSource = null;
                dgvInventario.DataSource = _inventoryB.GetLowStockAlerts(9999);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al refrescar tabla: " + ex.Message);
            }
        }

        private void gbRegistro_Enter(object sender, EventArgs e)
        {

        }
    }
}
