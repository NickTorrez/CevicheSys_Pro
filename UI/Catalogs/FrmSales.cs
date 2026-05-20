using CevicheSys_Pro.DataProcess;
using CevicheSys_Pro;
using CevicheSys_Pro.Data;
using CevicheSys_Pro.UI.Catalogs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CevicheSys_Pro.UI.Catalogs
{
    public partial class FrmSales : Form
    {
        private SaleBusiness _business;

        public FrmSales(SaleBusiness business)
        {
            InitializeComponent();
            _business = business;
            this.Text = "Punto de Venta";
        }

        // Este es el evento compartido para los 15+ botones
        private void AgregarProducto_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Leemos el nombre y el precio (asegúrate de tener el precio en la propiedad Tag)
            string nombreProducto = btn.Text.Split('\n')[0].Trim();

            // Verificación de seguridad por si el Tag está vacío
            if (btn.Tag == null)
            {
                MessageBox.Show("Falta el precio en la propiedad Tag del botón: " + btn.Name);
                return;
            }

            decimal precio = Convert.ToDecimal(btn.Tag);

            AgregarAlPedido(nombreProducto, precio);
        }

        private void AgregarAlPedido(string nombre, decimal precio)
        {
            // Lógica inteligente: Si el producto ya está en la lista, sumamos 1 a la cantidad
            foreach (DataGridViewRow row in dgvPedido.Rows)
            {
                if (row.Cells[0].Value.ToString() == nombre)
                {
                    int cantActual = Convert.ToInt32(row.Cells[1].Value);
                    row.Cells[1].Value = cantActual + 1;
                    row.Cells[3].Value = (cantActual + 1) * precio;
                    ActualizarTotal();
                    return;
                }
            }

            // Si es nuevo, lo agregamos normal
            dgvPedido.Rows.Add(nombre, 1, precio, precio);
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvPedido.Rows)
            {
                total += Convert.ToDecimal(row.Cells[3].Value);
            }
            // Mostramos en Córdobas
            lblTotal.Text = $"C$ {total:N2}";
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (dgvPedido.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en el pedido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Aquí llamaríamos a _business.ProcessSale(...) en el futuro
            MessageBox.Show("Venta procesada exitosamente.", "CevicheSys-Pro");
            dgvPedido.Rows.Clear();
            ActualizarTotal();
        }

        private void FrmSales_Load(object sender, EventArgs e)
        {

        }

        private void btnFinalizar_Click_1(object sender, EventArgs e)
        {
            if (dgvPedido.Rows.Count == 0) return;

            if (MessageBox.Show("¿Finalizar venta?", "CevicheSys", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Sale nuevaVenta = new Sale();

                // Usamos el método de tu clase para asignar el total
                string totalLimpio = lblTotal.Text.Replace("C$", "").Trim();
                double totalDouble = Convert.ToDouble(totalLimpio);

                // Llamamos a tu método de comportamiento
                nuevaVenta.CalculateTotal(totalDouble, 1);

                // Pasamos los productos de la tabla a la lista de la venta
                foreach (DataGridViewRow row in dgvPedido.Rows)
                {
                    // Verificamos que la fila no sea la fila nueva vacía y que la celda tenga valor
                    if (row.Cells[0].Value != null)
                    {
                        nuevaVenta.Items.Add(row.Cells[0].Value.ToString());
                    }
                }

                string resultado = _business.ProcessSale(nuevaVenta);
                MessageBox.Show(resultado);

                dgvPedido.Rows.Clear();
                ActualizarTotal();
            }
        }

        private void dgvPedido_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvPedido.Rows.RemoveAt(e.RowIndex);
                ActualizarTotal();
            }
        }
    }
}
