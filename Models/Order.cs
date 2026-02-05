using pr3.Deliveries;
using pr3.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3.Models
{
    public class Order
    {
        private readonly List<OrderItem> _items = new();

        public IPayment Payment { get; set; }
        public IDelivery Delivery { get; set; }

        public void AddItem(OrderItem item)
        {
            _items.Add(item);
        }

        public double GetTotalPrice()
        {
            return _items.Sum(i => i.TotalPrice);
        }

        public IReadOnlyList<OrderItem> Items => _items;
    }
}
