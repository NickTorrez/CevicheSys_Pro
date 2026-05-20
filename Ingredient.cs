using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Ingredient
    {
        // 1. Private Fields (Encapsulation)
        private int _id;
        private string _name;
        private string _type;
        private DateOnly _expirationDate;
        private string _origin;
        private int _stock;

        // 2. Public Properties
        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }
        public string Type { get => _type; set => _type = value; }
        public DateOnly ExpirationDate { get => _expirationDate; set => _expirationDate = value; }
        public string Origin { get => _origin; set => _origin = value; }

        // NUEVAS PROPIEDADES (Las que te marcan error)
        public double Price { get; set; }    // Para el costo del insumo
        public string Unit { get; set; }     // Libras, Onzas, etc.
        public string Category { get; set; } // Mariscos, Vegetales, etc.
        public int MinStock { get; set; }    // Para las alertas de stock bajo

        public int Stock
        {
            get => _stock;
            set
            {
                // Business rule: Stock cannot be negative
                if (value < 0) _stock = 0;
                else _stock = value;
            }
        }

        // 3. Constructor without parameters (Default state)
        public Ingredient()
        {
            _id = 0;
            _name = string.Empty;
            _type = string.Empty;
            _expirationDate = DateOnly.FromDateTime(DateTime.Today);
            _origin = string.Empty;
            _stock = 0;
        }

        // 4. Constructor with parameters (Complete initialization)
        public Ingredient(int id, string name, string type, DateOnly expirationDate, string origin, int stock)
        {
            _id = id;
            _name = name;
            _type = type;
            _expirationDate = expirationDate;
            _origin = origin;
            _stock = stock;
        }

        // 5. Methods (Business Actions)
        public void AddStock(int quantity) => Stock += quantity;

        public void ReduceStock(int quantity) => Stock -= quantity;

        public bool IsExpired()
        {
            return DateOnly.FromDateTime(DateTime.Today) > _expirationDate;
        }
        public void VerifyQuality()
        {
            // Lógica para verificar el estado físico del ingrediente (ej. frescura)
        }
    }

    
}