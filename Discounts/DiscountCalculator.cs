using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3.Discounts
{
    public class DiscountCalculator
    {
        private readonly List<IDiscountRule> _rules = new();

        public void AddRule(IDiscountRule rule)
        {
            _rules.Add(rule);
        }

        public double Calculate(double total)
        {
            foreach (var rule in _rules)
                total = rule.Apply(total);

            return total;
        }
    }
}
