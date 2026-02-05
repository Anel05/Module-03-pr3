using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3.Discounts
{
    public class PercentageDiscount : IDiscountRule
    {
        private readonly double _percent;

        public PercentageDiscount(double percent)
        {
            _percent = percent;
        }

        public double Apply(double total)
        {
            return total - total * _percent / 100;
        }
    }
}
