using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Report
    {
        // 1. Atributos privados
        private int _id;
        private string _type;
        private DateTime _startDate;
        private DateTime _endDate;

        // 2. Propiedades
        public int Id { get => _id; set => _id = value; }
        public string Type { get => _type; set => _type = value; }
        public DateTime StartDate { get => _startDate; set => _startDate = value; }
        public DateTime EndDate { get => _endDate; set => _endDate = value; }

        // 3. Constructor sin parámetros
        public Report()
        {
            _id = 0;
            _type = string.Empty;
            _startDate = DateTime.Today;
            _endDate = DateTime.Today;
        }

        // 4. Constructor con parámetros
        public Report(int id, string type, DateTime startDate, DateTime endDate)
        {
            _id = id;
            _type = type;
            _startDate = startDate;
            _endDate = endDate;
        }

        // 5. Métodos de Comportamiento
        public void GenerateReport() { /* Lógica de generación */ }

        public double CalculateEarnings()
        {
            // Se utiliza double para mantener la precisión monetaria del sistema
            double totalEarnings = 0.0;

            // La lógica aquí restará los gastos de las ventas en el rango de fechas
            // totalEarnings = CalculateTotalSales() - CalculateTotalExpenses();

            return totalEarnings;
        }
    }
}