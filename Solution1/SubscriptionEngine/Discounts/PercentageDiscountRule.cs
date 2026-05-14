// <copyright file="PercentageDiscountRule.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Discounts
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Percentage discount rule with start and end date.
    /// </summary>
    public class PercentageDiscountRule : IPricingRule
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PercentageDiscountRule"/> class with the specified name, discount percentage,.
        /// and active date range.
        /// </summary>
        /// <param name="name">The name of the discount rule. Cannot be null.</param>
        /// <param name="discountPercent">The percentage value of the discount to apply. Must be between 0.0 and 100.0.</param>
        /// <param name="startDate">The date and time when the discount becomes active. If null, the rule is active from the earliest possible
        /// date.</param>
        /// <param name="endDate">The date and time when the discount expires. If null, the rule remains active until the latest possible
        /// date.</param>
        public PercentageDiscountRule(string name, double discountPercent, DateTime startDate, DateTime endDate)
        {
            this.Name = name;
            this.DiscountPercent = discountPercent;
            this.StartDate = startDate;
            this.EndDate = endDate;
        }

        /// <summary>
        /// Gets the name associated with this instance.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the discount percentage applied to the current item or transaction.
        /// </summary>
        public double DiscountPercent { get; }

        /// <summary>
        /// Gets the start date associated with this instance.
        /// </summary>
        public DateTime StartDate { get; }

        /// <summary>
        /// Gets the end date.
        /// </summary>
        public DateTime EndDate { get; }

        /// <summary>
        /// Calculates the discounted price for a user based on the specified date and the current discount period.
        /// </summary>
        /// <param name="originalPrice">The original price of the item before any discount is applied. Must be a non-negative value.</param>
        /// <param name="user">The user for whom the discount is being applied. Used to determine eligibility or context for the discount.</param>
        /// <param name="dateTime">The date and time at which the discount is evaluated. The discount is only applied if this date falls within
        /// the active discount period.</param>
        /// <returns>The price after applying the discount if the date is within the discount period; otherwise, the original
        /// price.</returns>
        public double ApplyDiscount(double originalPrice, User user, DateTime dateTime)
        {
            if (dateTime.Date < this.StartDate || dateTime.Date > this.EndDate)
            {
                return originalPrice;
            }

            return originalPrice * (100 - this.DiscountPercent);
        }
    }
}
