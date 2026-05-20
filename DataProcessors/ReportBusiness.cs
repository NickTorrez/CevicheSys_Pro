using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class ReportBusiness
    {
        private List<Report> _reportsHistory;
        private DataService<Report> _dataService;

        // Referencias a otros negocios para obtener datos reales
        private SaleBusiness _saleBusiness;
        private ExpenseBusiness _expenseBusiness;

        public ReportBusiness(SaleBusiness saleBus, ExpenseBusiness expBus)
        {
            _dataService = new DataService<Report>("reports_log.json");
            _reportsHistory = _dataService.LoadData();
            _saleBusiness = saleBus;
            _expenseBusiness = expBus;
        }

        public Report GenerateFinancialSummary(DateTime start, DateTime end)
        {
            // 1. Obtener datos de las otras capas de negocio
            double totalSales = _saleBusiness.GetSalesHistory()
                .Where(s => s.DateTime >= start && s.DateTime <= end)
                .Sum(s => s.Total);

            double totalExpenses = _expenseBusiness.GetAllExpenses()
                .Where(e => e.Date >= start && e.Date <= end)
                .Sum(e => e.Amount);

            // 2. Crear el objeto Report con el resultado
            double earnings = totalSales - totalExpenses;

            Report newReport = new Report(
                _reportsHistory.Count + 1,
                "Financiero",
                start,
                end
            );

            // Guardar registro del reporte generado
            _reportsHistory.Add(newReport);
            _dataService.SaveData(_reportsHistory);

            return newReport;
        }

        // Agrega esto dentro de tu clase ReportBusiness
        public List<Report> GetHistory()
        {
            return _reportsHistory;
        }
    }
}
