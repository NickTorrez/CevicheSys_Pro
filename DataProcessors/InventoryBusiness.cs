using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class InventoryBusiness
    {
        private List<Ingredient> _inventory;
        private DataService<Ingredient> _dataService;

        public InventoryBusiness()
        {
            _dataService = new DataService<Ingredient>("inventory.json");
            _inventory = _dataService.LoadData() ?? new List<Ingredient>(); // Evita nulos
        }

        // NUEVO MÉTODO: Para agregar o actualizar productos completos
        public void SaveIngredient(Ingredient newIngredient)
        {
            var existing = _inventory.FirstOrDefault(i => i.Id == newIngredient.Id);

            if (existing != null)
            {
                // Si ya existe (por ID), actualizamos sus valores
                existing.Name = newIngredient.Name;
                existing.Stock = newIngredient.Stock;
                existing.Price = newIngredient.Price;
                existing.Unit = newIngredient.Unit;
                existing.Category = newIngredient.Category;
            }
            else
            {
                // Si es nuevo, lo añadimos a la lista
                _inventory.Add(newIngredient);
            }

            _dataService.SaveData(_inventory); // Guardamos en el JSON
        }



        // Método para procesar una recepción de productos
        public void ProcessReception(int ingredientId, int quantity)
        {
            var item = _inventory.FirstOrDefault(i => i.Id == ingredientId);
            if (item != null)
            {
                item.AddStock(quantity);
                _dataService.SaveData(_inventory);
            }
        }

        public List<Ingredient> GetAll() => _inventory; // Para ver todo sin filtros

        // Alerta de stock bajo para la cocina
        public List<Ingredient> GetLowStockAlerts(int minimumThreshold)
        {
            return _inventory.Where(i => i.Stock <= minimumThreshold).ToList();
        }

       
    }
}
