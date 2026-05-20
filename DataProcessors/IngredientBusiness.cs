using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class IngredientBusiness
    {
        // 1. Atributos privados
        private List<Ingredient> _ingredientsList;
        private DataService<Ingredient> _dataService;
        private readonly string _fileName = "inventory.json";

        // 2. Constructor: Carga los datos al iniciar
        public IngredientBusiness()
        {
            _dataService = new DataService<Ingredient>(_fileName);
            _ingredientsList = _dataService.LoadData();
        }

        // 3. Métodos Públicos (Interacción con la UI)

        // Obtener toda la lista para llenar tus DataGridView
        public List<Ingredient> GetInventory() => _ingredientsList;

        // Agregar un nuevo ingrediente con validaciones de "Ingeniería"
        public string AddIngredient(Ingredient newIngredient)
        {
            // Regla 1: El nombre es obligatorio
            if (string.IsNullOrWhiteSpace(newIngredient.Name))
                return "Error: El nombre del ingrediente es obligatorio.";

            // Regla 2: No permitir ingresar productos ya vencidos
            if (newIngredient.IsExpired())
                return $"Error: No se puede registrar '{newIngredient.Name}' porque ya está vencido.";

            // Regla 3: El stock inicial no puede ser negativo (Reforzando la lógica del objeto)
            if (newIngredient.Stock < 0)
                newIngredient.Stock = 0;

            _ingredientsList.Add(newIngredient);
            _dataService.SaveData(_ingredientsList);
            return "Ingrediente agregado exitosamente al inventario.";
        }

        // Método de consulta: Buscar ingredientes por tipo (Ej: Mariscos, Vegetales)
        public List<Ingredient> GetIngredientsByType(string type)
        {
            return _ingredientsList.Where(i => i.Type.ToLower() == type.ToLower()).ToList();
        }

        // 4. Lógica Especial de Cevichería (Alertas)

        // Devuelve una lista de lo que está por vencer o ya venció
        public List<Ingredient> CheckExpiredStock()
        {
            return _ingredientsList.Where(i => i.IsExpired()).ToList();
        }

        // Actualizar stock cuando se hace una compra (DeliverIngredient)
        public void UpdateStock(int id, int quantity)
        {
            var ingredient = _ingredientsList.FirstOrDefault(i => i.Id == id);
            if (ingredient != null)
            {
                ingredient.AddStock(quantity);
                _dataService.SaveData(_ingredientsList);
            }
        }
    }
}
