using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Order
    {
        // 1. Atributos privados (Encapsulamiento)
        private int _id;
        private string _status;
        private double _total;

        // 2. Propiedades públicas con métodos get y set
        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public string Status
        {
            get => _status;
            set => _status = value;
        }

        public double Total
        {
            get => _total;
            set => _total = value;
        }

        // 3. Constructor sin parámetros (Estado inicial seguro)
        // Según el estándar: strings -> string.Empty, números -> 0
        public Order()
        {
            _id = 0;
            _status = "Pending";
            _total = 0.0;
        }

        // 4. Constructor con parámetros (Inicialización completa)
        public Order(int id, string status, double total)
        {
            _id = id;
            _status = status;
            _total = total;
        }

        // 5. Métodos de Comportamiento
        public void CalculateTotal()
        {
            // Esta lógica sumará los precios de los productos asignados al pedido
            // Es vital para la integridad del cobro
        }

        public void ChangeStatus(string newStatus)
        {
            // Validación: No permitimos estados vacíos
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                _status = newStatus;
            }
        }
    }

    
}