using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CevicheSys_Pro
{
    public class Inventory
    {
        // 1. Atributos privados
        private List<Ingredient> _products;

        // 2. Propiedades
        public List<Ingredient> Products { get => _products; set => _products = value; }

        // 3. Constructor sin parámetros
        public Inventory()
        {
            _products = new List<Ingredient>();
        }

        // 4. Constructor con parámetros
        public Inventory(List<Ingredient> products)
        {
            _products = products;
        }

        // 5. Métodos de Comportamiento
        public void AddProduct(Ingredient product) => _products.Add(product);

        public void UpdateStock(int id, int newQuantity)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Stock = newQuantity;
            }
        }

        public int GetStock(int id) => _products.FirstOrDefault(p => p.Id == id)?.Stock ?? 0;

        public void GenerateAlert() { /* Lógica para avisar de stock bajo */ }
    }

   
}