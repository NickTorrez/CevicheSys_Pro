using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Payment
    {
        // 1. Atributos privados
        private int _id;
        private string _method;
        private double _amount;

        // 2. Propiedades con métodos get/set
        public int Id { get => _id; set => _id = value; }

        public string Method
        {
            get => _method;
            set => _method = string.IsNullOrWhiteSpace(value) ? "Cash" : value;
        }

        public double Amount
        {
            get => _amount;
            set { if (value >= 0) _amount = value; }
        }

        // 3. Constructor sin parámetros (Estado inicial seguro)
        public Payment()
        {
            _id = 0;
            _method = "Cash";
            _amount = 0.0;
        }

        // 4. Constructor con parámetros (Inicialización completa)
        public Payment(int id, string method, double amount)
        {
            _id = id;
            _method = method;
            _amount = amount;
        }

        // 5. Métodos de Comportamiento
        public void ProcessPayment()
        {
            // Lógica para procesar la transacción (ej. cambiar estado de la venta)
        }
    }

    
}