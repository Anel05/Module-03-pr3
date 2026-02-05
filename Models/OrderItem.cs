using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3.Models
{
    public class OrderItem
    {
        public string Name { get; }
        public int Quantity { get; }
        public double Price { get; }

        public OrderItem(string name, int quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public double TotalPrice => Quantity * Price;
    }
}
