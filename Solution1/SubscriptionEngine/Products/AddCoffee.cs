using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Products
{
    public class AddCoffee
    {
        public Guid SupplierGuid { get; set; }

        public string Name { get; set; }

        public string Origin { get; set; }

        public RoastType Roast { get; set; }

        public List<string> FlavorNotes { get; set; } = new List<string>();

        public List<int> BagSize { get; set; }

        public double PricePerSize { get; set; }
    }
}
