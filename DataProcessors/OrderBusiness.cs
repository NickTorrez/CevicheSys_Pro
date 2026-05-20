using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcess
{
    public class OrderBusiness
    {
        private List<Order> _ordersList;
        private DataService<Order> _dataService;
        private readonly string _fileName = "orders.json";

        public OrderBusiness()
        {
            _dataService = new DataService<Order>(_fileName);
            _ordersList = _dataService.LoadData();
        }

        public List<Order> GetAllOrders() => _ordersList;

        public string CreateOrder(Order newOrder)
        {
            if (newOrder.Total < 0)
                return "Error: El total del pedido no puede ser negativo.";

            _ordersList.Add(newOrder);
            _dataService.SaveData(_ordersList);
            return "Pedido creado exitosamente.";
        }

        public void UpdateOrderStatus(int orderId, string newStatus)
        {
            var order = _ordersList.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                order.ChangeStatus(newStatus);
                _dataService.SaveData(_ordersList);
            }
        }
    }
}
