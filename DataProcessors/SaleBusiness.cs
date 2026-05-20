using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using CevicheSys_Pro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
   

    public class SaleBusiness
    {
        private List<Sale> _salesList;
        private DataService<Sale> _dataService;
        private readonly string _fileName = "sales.json";

        public SaleBusiness()
        {
            _dataService = new DataService<Sale>(_fileName);
            _salesList = _dataService.LoadData();
        }

        public List<Sale> GetSalesHistory() => _salesList;

        public string ProcessSale(Sale newSale)
        {
            // Regla de Negocio: No se registran ventas con total 0
            if (newSale.Total <= 0)
                return "Error: No se puede procesar una venta sin monto.";

            if (newSale.Items.Count == 0)
                return "Error: La venta debe contener al menos un producto.";

            newSale.Status = "Completed";
            _salesList.Add(newSale);
            _dataService.SaveData(_salesList);

            return "Venta procesada y registrada exitosamente.";
        }
    }
}
