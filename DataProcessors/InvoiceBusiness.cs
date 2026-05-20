using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcessors
{
    public class InvoiceBusiness
    {
        private List<Invoice> _invoicesList;
        private DataService<Invoice> _dataService;

        public InvoiceBusiness()
        {
            _dataService = new DataService<Invoice>("invoices.json");
            _invoicesList = _dataService.LoadData();
        }

        public int GetNextInvoiceNumber()
        {
            return _invoicesList.Count > 0 ? _invoicesList.Max(i => i.Id) + 1 : 1;
        }

        public string ValidateAndSave(Invoice invoice)
        {
            if (!invoice.ValidateInvoice())
                return "Error: La factura no tiene un monto válido.";

            _invoicesList.Add(invoice);
            _dataService.SaveData(_invoicesList);
            return "Factura legalizada y guardada.";
        }
    }
}
