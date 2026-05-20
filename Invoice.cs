using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Invoice
    {
        // 1. Atributos privados
        private int _id;
        private DateTime _date;
        private double _total;

        // 2. Propiedades con métodos get/set
        public int Id { get => _id; set => _id = value; }
        public DateTime Date { get => _date; set => _date = value; }

        // Total con protección de escritura externa
        public double Total { get => _total; private set => _total = value; }

        // 3. Constructor sin parámetros (Estado inicial seguro)
        public Invoice()
        {
            _id = 0;
            _date = DateTime.Now;
            _total = 0.0;
        }

        // 4. Constructor con parámetros (Inicialización completa)
        public Invoice(int id, DateTime date, double total)
        {
            _id = id;
            _date = date;
            _total = total;
        }

        // 5. Métodos de Comportamiento
        public void CalculateTotal()
        {
            // Lógica para sumar los montos de la venta asociada
        }

        public bool ValidateInvoice() => _total > 0;
    }
}