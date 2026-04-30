using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public interface IPricingRule
    {
        string Name { get; }

        double DiscountPercent { get; }

        double ApplyDiscount(double originalPrice, User user, DateTime dateTime);
    }
}
