// <copyright file="CoffeeProduct.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Products;

    /// <summary>
    /// Represents coffee product.
    /// </summary>
    public class CoffeeProduct : Product
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CoffeeProduct"/> class.
        /// </summary>
        /// <param name="supplierGuid">The supplier guid.</param>
        /// <param name="name">The name.</param>
        /// <param name="origin">The origin.</param>
        /// <param name="roast">The roast.</param>
        /// <param name="flavorNotes">The flavor notes.</param>
        /// <param name="bagSize">The bag size.</param>
        /// <param name="pricePerSize">The price per size.</param>
        public CoffeeProduct(
            Guid supplierGuid,
            string name,
            string origin,
            RoastType roast,
            List<string> flavorNotes,
            List<int> bagSize,
            double pricePerSize)
            : base(name, supplierGuid)
        {
            this.Origin = origin;
            this.Roast = roast;
            this.FlavorNotes = flavorNotes;
            this.BagSize = bagSize;
            this.PricePerSize = pricePerSize;
        }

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
        public List<string> FlavorNotes { get; set; }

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
