using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro 
{
    public class Supplier
    {
        // 1. Atributos privados (Encapsulamiento)
        private int _id;
        private string _name;
        private string _phone;
        private string _ruc;
        private string _address;
        private int _yearsOfRelationship;

        // 2. Propiedades con métodos get/set
        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public string Ruc { get => _ruc; set => _ruc = value; }
        public string Address { get => _address; set => _address = value; }
        public int YearsOfRelationship { get => _yearsOfRelationship; set => _yearsOfRelationship = value; }

        // 3. Constructor sin parámetros (Estado válido por defecto)
        public Supplier()
        {
            _id = 0;
            _name = string.Empty; // Evitamos valores nulos
            _phone = string.Empty;
            _ruc = string.Empty;
            _address = string.Empty;
            _yearsOfRelationship = 0;
        }

        // 4. Constructor con parámetros (Inicialización completa)
        public Supplier(int id, string name, string phone, string ruc, string address, int years)
        {
            _id = id;
            _name = name;
            _phone = phone;
            _ruc = ruc;
            _address = address;
            _yearsOfRelationship = years;
        }

        public void Register()
        {
            if (ValidateRUC(_ruc)) { /* Lógica para registrar */ }
        }

        public void Update() { /* Lógica para actualizar datos */ }

        public void Consult() { /* Lógica para consultar información del proveedor */ }

        public void DeliverIngredient()
        {
            // Lógica para procesar la entrega de insumos al inventario
        }

        // 5. Validación interna (Privada por seguridad)
        private bool ValidateRUC(string ruc) => !string.IsNullOrEmpty(ruc) && ruc.Length >= 10;
    }
}