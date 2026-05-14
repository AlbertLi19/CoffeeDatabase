// <copyright file="IPricingRule.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for pricing rule.
    /// </summary>
    public interface IPricingRule
    {
        /// <summary>
        /// Gets the pricing rule name.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the discount percentage applied by the pricing rule.
        /// </summary>
        double DiscountPercent { get; }

        /// <summary>
        /// Applies the pricing rule discount.
        /// </summary>
        /// <param name="originalPrice">The original price.</param>
        /// <param name="user">The user receiving the discount.</param>
        /// <param name="dateTime">The date and time used to evaluate the rule.</param>
        /// <returns>The discounted price.</returns>
        double ApplyDiscount(double originalPrice, User user, DateTime dateTime);
    }
}
