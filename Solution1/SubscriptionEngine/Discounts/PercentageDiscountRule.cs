using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Discounts
{
    public class PercentageDiscountRule : IPricingRule
    {
        public PercentageDiscountRule(string name, double discountPercent, DateTime startDate, DateTime endDate)
        {
            this.Name = name;
            this.DiscountPercent = discountPercent;
            if (startDate == null)
            {
                StartDate = DateTime.MinValue;
            }
            else
            {
                StartDate = startDate;
            }

            if (endDate == null)
            {
                EndDate = DateTime.MaxValue;
            }
            else
            {
                EndDate = endDate;
            }

        }

        public double ApplyDiscount(double originalPrice, User user, DateTime dateTime)
        {
            if (dateTime.Date < StartDate || dateTime.Date > EndDate)
            {
                return originalPrice;
            }

            return originalPrice * (100 - this.DiscountPercent);
        }

        public string Name { get; }

        public double DiscountPercent { get; }

        public DateTime StartDate { get; }

        public DateTime EndDate { get; }
    }
}
