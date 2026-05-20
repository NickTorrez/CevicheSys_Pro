using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CevicheSys_Pro.Data
{
    public class DataService<T>
    {
        private readonly string _filePath;

        // Constructor: Le decimos al servicio qué nombre de archivo usar
        public DataService(string fileName)
        {
            _filePath = fileName;
        }

        // Método para guardar: Convierte la lista en texto y la escribe en el archivo
        public void SaveData(List<T> data)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(_filePath, jsonString);
        }

        // Método para cargar: Lee el texto y lo convierte de vuelta a una lista
        public List<T> LoadData()
        {
            // Si el archivo no existe, devolvemos una lista vacía para no romper el programa
            if (!File.Exists(_filePath)) return new List<T>();

            string jsonString = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
        }
    }
}
