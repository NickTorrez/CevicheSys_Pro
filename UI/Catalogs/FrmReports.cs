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
using CevicheSys_Pro.Domain;      // Para el objeto Report

namespace CevicheSys_Pro.UI.Catalogs
{
    public partial class FrmReports : Form
    {
        private readonly ReportBusiness _reportB;
        private readonly SaleBusiness _saleB;
        private readonly ExpenseBusiness _expenseB;

        public FrmReports(ReportBusiness reportBusiness, SaleBusiness saleBus, ExpenseBusiness expBus)
        {
            InitializeComponent();
            _reportB = reportBusiness;
            _saleB = saleBus;
            _expenseB = expBus;

            this.Text = "Reportes Financieros"; // Se mostrará en el lblTitulo del menú
        }

        private void FrmReports_Load(object sender, EventArgs e)
        {
            // Ajustar fechas por defecto: desde el inicio del mes hasta hoy
            dtpDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpHasta.Value = DateTime.Now;

            ConfigurarGrilla();
            ActualizarHistorial(); // Para que al abrir ya veas reportes pasados[cite: 1]
        }

        private void ConfigurarGrilla()
        {
            dgvHistorialReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorialReportes.ReadOnly = true;
            dgvHistorialReportes.AllowUserToAddRows = false;
            dgvHistorialReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorialReportes.BackgroundColor = System.Drawing.Color.WhiteSmoke;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime inicio = dtpDesde.Value.Date;
                DateTime fin = dtpHasta.Value.Date.AddHours(23).AddMinutes(59);

                // 1. Ejecutar la lógica de negocio para generar el reporte
                Report nuevoReporte = _reportB.GenerateFinancialSummary(inicio, fin);

                // 2. Obtener datos reales de ventas y gastos para los labels del dashboard
                double ventas = _saleB.GetSalesHistory()
                    .Where(s => s.DateTime >= inicio && s.DateTime <= fin)
                    .Sum(s => s.Total);

                double gastos = _expenseB.GetAllExpenses()
                    .Where(ex => ex.Date >= inicio && ex.Date <= fin)
                    .Sum(ex => ex.Amount);

                double ganancia = ventas - gastos;

                // 3. Actualizar la interfaz (El Dashboard)[cite: 1]
                lblTotalVentas.Text = $"INGRESOS: C$ {ventas:N2}";
                lblTotalGastos.Text = $"GASTOS: C$ {gastos:N2}";
                lblGanancia.Text = $"GANANCIA: C$ {ganancia:N2}";

                MessageBox.Show("Reporte generado y guardado en el historial.", "CevicheSys-Pro");

                // 4. Refrescar el historial de reportes generados[cite: 1]
                // Como GenerateFinancialSummary ya devuelve el objeto Report, la lista interna cambió
                ActualizarHistorial();

                MessageBox.Show("Reporte financiero generado con éxito.", "CevicheSys-Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ActualizarHistorial()
        {
            dgvHistorialReportes.DataSource = null;
            dgvHistorialReportes.DataSource = _reportB.GetHistory().OrderByDescending(r => r.Id).ToList();
        }
    }
}
