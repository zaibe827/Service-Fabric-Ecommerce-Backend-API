using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceFabric.ECommerce.CheckoutService.Model
{
    public class CheckoutSummary
    {
        public List<CheckoutProduct> Products { get; set; }

        public decimal TotalPrice => Products?.Sum(p => p.Price) ?? 0m;

        public DateTime Date { get; set; }
    }
}