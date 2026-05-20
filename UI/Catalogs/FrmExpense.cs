using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CevicheSys_Pro.DataProcess; // Capa de Negocio
using CevicheSys_Pro.Domain;      // Para el objeto Expense

namespace CevicheSys_Pro.UI.Catalogs
{
    public partial class FrmExpense : Form
    {
        private readonly ExpenseBusiness _expenseB;
        public FrmExpense(ExpenseBusiness expenseBusiness)
        {
            InitializeComponent();
            // Recibimos la instancia desde el FrmMenu
            _expenseB = expenseBusiness;

            // Texto para el lblTitulo del FrmMenu
            this.Text = "Control de Gastos";
        }

        private void gbGatos_Enter(object sender, EventArgs e)
        {

        }

        private void FrmExpense_Load(object sender, EventArgs e)
        {
            ConfigurarInterfaz();
            ActualizarTabla();
        }

        private void ConfigurarInterfaz()
        {
            // Configuración del DataGridView[cite: 1]
            dgvGastos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGastos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGastos.ReadOnly = true;
            dgvGastos.AllowUserToAddRows = false;

            // Cargar categorías básicas
            cmbCategoria.Items.AddRange(new string[] { "Suministros", "Servicios Básicos", "Local", "Mantenimiento", "Otros" });
            cmbCategoria.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Crear el objeto con los datos de la UI[cite: 1]
                var nuevoGasto = new Expense
                {
                    Id = Guid.NewGuid().GetHashCode(), // Generación simple de ID
                    Description = txtDescripcion.Text.Trim(),
                    Amount = (double)numMonto.Value,
                    Date = dtpFecha.Value
                };

                // 2. Llamar a la capa de negocio y recibir respuesta[cite: 1]
                string resultado = _expenseB.AddExpense(nuevoGasto);

                if (resultado.StartsWith("Error"))
                {
                    MessageBox.Show(resultado, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(resultado, "CevicheSys-Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    ActualizarTabla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar gasto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ActualizarTabla()
        {
            // Refrescar la tabla con la lista de la capa de negocio[cite: 1]
            dgvGastos.DataSource = null;
            dgvGastos.DataSource = _expenseB.GetAllExpenses();

            // Opcional: Mostrar el total acumulado en algún label si lo deseas
            // lblTotalAcumulado.Text = $"Total: C$ {_expenseB.GetTotalExpenses():N2}";[cite: 1]
        }

        private void LimpiarCampos()
        {
            txtDescripcion.Clear();
            numMonto.Value = 0;
            dtpFecha.Value = DateTime.Now;
            txtDescripcion.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
    
}
