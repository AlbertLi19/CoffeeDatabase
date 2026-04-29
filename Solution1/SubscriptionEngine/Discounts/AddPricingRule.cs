using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Discounts
{
    public class AddPricingRule
    {
        public string Name { get; set; }

        public double DiscountPercentage { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


    }
}
