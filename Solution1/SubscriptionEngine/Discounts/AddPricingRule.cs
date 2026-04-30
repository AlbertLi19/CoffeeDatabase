// <copyright file="AddPricingRule.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Discounts
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Add Pricing Rule Request.
    /// </summary>
    public class AddPricingRule
    {
        /// <summary>
        /// Gets or sets the name associated with the object.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the discount percentage to apply to the total price.
        /// </summary>
        /// <remarks>The value should typically be between 0 and 100 exclusive, representing a percentage reduction.
        /// Values outside this range may result in unexpected behavior.</remarks>
        public double DiscountPercentage { get; set; }

        /// <summary>
        /// Gets or sets the start date for the associated event or operation.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date for the period or event.
        /// </summary>
        public DateTime EndDate { get; set; }


    }
}
