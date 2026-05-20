using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Reception
    {
        // 1. Atributos privados
        private int _id;
        private DateTime _date;
        private string _status;

        // 2. Propiedades
        public int Id { get => _id; set => _id = value; }
        public DateTime Date { get => _date; set => _date = value; }
        public string Status { get => _status; set => _status = value; }

        // 3. Constructor sin parámetros
        public Reception()
        {
            _id = 0;
            _date = DateTime.Now;
            _status = "Pending";
        }

        // 4. Constructor con parámetros
        public Reception(int id, DateTime date, string status)
        {
            _id = id;
            _date = date;
            _status = status;
        }

        // 5. Métodos de Comportamiento
        public void VerifyProducts() { /* Lógica para comparar con factura */ }
        public void RegisterIncidents() { /* Documentar daños o faltantes */ }
    }
}