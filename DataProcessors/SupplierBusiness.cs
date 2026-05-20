using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.Data
{
    public class SupplierBusiness
    {
        // Fields
        private List<Supplier> _suppliersList;
        private DataService<Supplier> _dataService;
        private readonly string _fileName = "suppliers.json";

        // Constructor
        public SupplierBusiness()
        {
            _dataService = new DataService<Supplier>(_fileName);
            // Load existing data from JSON into the memory list
            _suppliersList = _dataService.LoadData();
        }

        // Method to get the list (Read)
        public List<Supplier> GetAllSuppliers()
        {
            return _suppliersList;
        }

        // Method to add with validation (Create)
        public string AddSupplier(Supplier newSupplier)
        {
            // Validation logic as requested
            if (string.IsNullOrWhiteSpace(newSupplier.Name))
            {
                return "Error: The supplier name cannot be empty.";
            }

            // Add to the in-memory list
            _suppliersList.Add(newSupplier);

            // Persist changes to JSON
            _dataService.SaveData(_suppliersList);

            return "Supplier added successfully.";
        }
    }
}
