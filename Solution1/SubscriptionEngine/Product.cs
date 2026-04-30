// <copyright file="Product.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents product.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Product"/> class.
    /// </remarks>
    /// <param name="name">The name.</param>
    /// <param name="supplierGuid">The supplier guid.</param>
    public abstract class Product(string name, Guid supplierGuid)
    {
        /// <summary>
        /// Gets the id.
        /// </summary>
        public Guid ID { get; } = Guid.NewGuid();

        /// <summary>
        /// Gets the supplier guid.
        /// </summary>
        public Guid SupplierGuid { get; } = supplierGuid;

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name { get; private set; } = name;
    }
}
