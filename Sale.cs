using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Sale
    {
        // 1. Atributos privados (Encapsulamiento)
        private int _id;
        private DateTime _dateTime;
        private string _serviceType;
        private double _total;
        private string _status;


        private List<string> _items;

       

        // 2. Propiedades públicas
        public int Id { get => _id; set => _id = value; }
        public DateTime DateTime { get => _dateTime; set => _dateTime = value; }
        public string ServiceType { get => _serviceType; set => _serviceType = value; }

        // El Total tiene un 'private set' porque solo los métodos de esta clase deben modificarlo
        public double Total { get => _total; private set => _total = value; }

        public string Status { get => _status; set => _status = value; }
        public List<string> Items { get => _items; set => _items = value; }

        // 3. Constructor sin parámetros (Estado inicial seguro)
        public Sale()
        {
            _id = 0;
            _dateTime = DateTime.Now; // Fecha y hora actual por defecto
            _serviceType = "Local";
            _total = 0.0;
            _status = "Pending";
            _items = new List<string>(); // Inicializamos la lista para evitar NullReferenceException
        }

        // 4. Constructor con parámetros (Inicialización completa)
        public Sale(int id, DateTime dateTime, string serviceType, string status, List<string> items)
        {
            _id = id;
            _dateTime = dateTime;
            _serviceType = serviceType;
            _status = status;
            _items = items;
            _total = 0.0; // Se calculará mediante el método correspondiente
        }

        // 5. Métodos de Comportamiento (Lógica de Negocio)

        public void CalculateTotal(double price, int quantity)
        {
            // Validación básica: no sumar precios negativos
            if (price > 0 && quantity > 0)
            {
                Total += price * quantity;
            }
        }

        public void RegisterSale()
        {
            // Esta lógica se conectará con SaleBusiness para guardar en el JSON
            _status = "Registered";
        }

        public void GenerateInvoice()
        {
            // Lógica para preparar los datos del PDF/Registro formal
        }

        public void GenerateTicket()
        {
            // Lógica para formato de impresión térmica rápida
        }
    }
}