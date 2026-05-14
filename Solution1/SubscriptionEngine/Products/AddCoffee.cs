// <copyright file="AddCoffee.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Products
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents add coffee.
    /// </summary>
    public class AddCoffee
    {
        /// <summary>
        /// Gets or sets the supplier guid.
        /// </summary>
        public Guid SupplierGuid { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the origin.
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// Gets or sets the roast.
        /// </summary>
        public RoastType Roast { get; set; }

        /// <summary>
        /// Gets or sets the flavor notes.
        /// </summary>
        public List<string> FlavorNotes { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the bag size.
        /// </summary>
        public List<int> BagSize { get; set; }

        /// <summary>
        /// Gets or sets the price per size.
        /// </summary>
        public double PricePerSize { get; set; }
    }
}
