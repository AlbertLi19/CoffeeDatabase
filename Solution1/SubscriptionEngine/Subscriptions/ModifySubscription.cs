// <copyright file="ModifySubscription.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Subscriptions
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents modify subscription.
    /// </summary>
    public class ModifySubscription
    {
        /// <summary>
        /// Gets or sets the subscription id.
        /// </summary>
        public Guid SubscriptionID { get; set; }

        /// <summary>
        /// Gets or sets the coffee selection strategy.
        /// </summary>
        public CoffeeSelectionStrategy CoffeeSelectionStrategy { get; set; }

        /// <summary>
        /// Gets or sets the bag size.
        /// </summary>
        public int BagSize { get; set; }

        /// <summary>
        /// Gets or sets the delivery frequency.
        /// </summary>
        public DeliveryFrequency DeliveryFrequency { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the subscription is active.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
