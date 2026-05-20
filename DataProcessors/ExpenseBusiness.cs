using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class ExpenseBusiness
    {
        private List<Expense> _expensesList;
        private DataService<Expense> _dataService;
        private readonly string _fileName = "expenses.json";

        public ExpenseBusiness()
        {
            _dataService = new DataService<Expense>(_fileName);
            _expensesList = _dataService.LoadData();
        }

        public List<Expense> GetAllExpenses() => _expensesList;

        public string AddExpense(Expense expense)
        {
            if (expense.Amount <= 0)
                return "Error: El monto del gasto debe ser mayor a cero.";

            if (string.IsNullOrWhiteSpace(expense.Description))
                return "Error: Debe proporcionar una descripción del gasto.";

            _expensesList.Add(expense);
            _dataService.SaveData(_expensesList);
            return "Gasto registrado correctamente.";
        }

        public double GetTotalExpenses() => _expensesList.Sum(e => e.Amount);
    }
}
