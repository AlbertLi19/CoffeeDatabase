// <copyright file="AddSubscription.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Subscriptions
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents add subscription.
    /// </summary>
    public class AddSubscription
    {
        /// <summary>
        /// Gets or sets the selection strategy.
        /// </summary>
        public CoffeeSelectionStrategy SelectionStrategy { get; set; }

        /// <summary>
        /// Gets or sets the bag size.
        /// </summary>
        public int BagSize { get; set; }

        /// <summary>
        /// Gets or sets the delivery frequency.
        /// </summary>
        public DeliveryFrequency DeliveryFrequency { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        public DateTime StartDate { get; set; }
    }
}
