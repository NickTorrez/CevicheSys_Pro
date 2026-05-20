using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro;

public class Expense
{
    // 1. Atributos privados(Encapsulamiento)
    private int _id;
    private string _description;
    private double _amount;
    private DateTime _date;
    private string _observations;

    // 2. Propiedades públicas
    public int Id { get => _id; set => _id = value; }

    public string Description { get => _description; set => _description = value; }

    public double Amount
    {
        get => _amount;
        set
        {
            // Validación: Un gasto no puede ser negativo
            if (value < 0) _amount = 0;
            else _amount = value;
        }
    }

    public DateTime Date { get => _date; set => _date = value; }

    public string Observations { get => _observations; set => _observations = value; }

    // 3. Constructor sin parámetros (Estado inicial seguro)
    public Expense()
    {
        _id = 0;
        _description = string.Empty;
        _amount = 0.0;
        _date = DateTime.Now;
        _observations = string.Empty;
    }

    // 4. Constructor con parámetros (Inicialización completa)
    public Expense(int id, string description, double amount, DateTime date, string observations)
    {
        _id = id;
        _description = description;
        _amount = amount;
        _date = date;
        _observations = observations;
    }

    // 5. Métodos de Comportamiento
    public void RegisterExpense()
    {
        // Esta lógica enviará el objeto a ExpenseBusiness para persistencia
    }

    public double GetBalance(double totalIncome)
    {
        // Calcula la diferencia entre ingresos y este gasto específico
        return totalIncome - _amount;
    }
}