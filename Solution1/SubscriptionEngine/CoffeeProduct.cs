using SubscriptionEngine.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class CoffeeProduct : Product
    {
        public string Origin { get; set; }

        public RoastType Roast {  get; set; }

        public List<string> FlavorNotes { get; set; }

        public List<int> BagSize { get; set; }

        public double PricePerSize { get; set; }

        public CoffeeProduct(Guid supplierGuid, string name, string origin, RoastType roast, List<string> flavorNotes, List<int> bagSize, double pricePerSize) : base(name, supplierGuid)
        {
            this.Origin = origin;
            this.Roast = roast;
            this.FlavorNotes = flavorNotes;
            this.BagSize = bagSize;
            this.PricePerSize = pricePerSize;
        }
    }
}
