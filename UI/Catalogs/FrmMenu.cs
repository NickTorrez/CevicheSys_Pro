using CevicheSys_Pro.DataProcess; // Donde están tus capas de negocio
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
    public partial class FrmMenu : Form
    {
        // Instancias ÚNICAS para todo el ciclo de vida de la app
        private SaleBusiness _saleB = new SaleBusiness();
        private InventoryBusiness _invB = new InventoryBusiness();
        private SupplierBusiness _suppB = new SupplierBusiness();
        private ExpenseBusiness _expB = new ExpenseBusiness();
        private ReportBusiness _repB;

        private Form _activeForm = null;
        public FrmMenu()
        {
            InitializeComponent();
            // ReportBusiness requiere ventas y gastos para cruzar datos
            try
            {
                _repB = new ReportBusiness(_saleB, _expB);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del sistema: " + ex.Message,
                                "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // MÉTODO MAESTRO: Abre cualquier formulario dentro del panel central
        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (_activeForm != null) _activeForm.Close();

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            this.pnlEscritorio.Controls.Add(childForm);
            this.pnlEscritorio.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();

            // Actualiza el título del Header
            lblTitulo.Text = childForm.Text.ToUpper();

            // ¡CLAVE!: Mostramos el botón de cerrar
            btnCerrarHijo.Visible = true;
            btnCerrarHijo.BringToFront(); // Asegura que el botón esté por encima del formulario

            ActivateButton(btnSender);
        }

        private Button currentButton;

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton(); // Quitamos el resaltado al botón anterior
                    Color color = Color.FromArgb(0, 150, 136); // Teal/Cian para la cevichería
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in pnlLateral.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(31, 30, 68); // Color original oscuro
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                }
            }
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            // Pasamos la instancia de negocio al formulario hijo
            OpenChildForm(new FrmSales(_saleB), sender);
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmInventory(_invB), sender);
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {

        }

        private void btnGastos_Click(object sender, EventArgs e)
        {

            // Este manejará envases, impuestos e ingredientes extra
            OpenChildForm(new FrmExpense(_expB), sender);

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmReports(_repB, _saleB, _expB), sender);
        }

        private void btnCerrarHijo_Click(object sender, EventArgs e)
        {
            if (_activeForm != null)
            {
                _activeForm.Close(); // Cierra el formulario actual (Inventario, Reportes, etc.)
                ResetMenu();        // Método para volver al estado inicial
            }
        }

        private void ResetMenu()
        {
            _activeForm = null;
            lblTitulo.Text = "PANTALLA PRINCIPAL"; // O el nombre de tu negocio
            btnCerrarHijo.Visible = false;         // Escondemos el botón porque ya no hay nada que cerrar
        }
    }
}
