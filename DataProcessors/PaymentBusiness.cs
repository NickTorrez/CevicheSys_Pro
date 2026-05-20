using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class PaymentBusiness
    {
        private List<Payment> _paymentsList;
        private DataService<Payment> _dataService;
        private readonly string _fileName = "payments.json";

        public PaymentBusiness()
        {
            _dataService = new DataService<Payment>(_fileName);
            _paymentsList = _dataService.LoadData();
        }

        public string RegisterPayment(Payment payment)
        {
            if (payment.Amount <= 0)
                return "Error: El monto del pago debe ser mayor a cero.";

            _paymentsList.Add(payment);
            _dataService.SaveData(_paymentsList);
            return "Pago procesado correctamente.";
        }
    }
}
