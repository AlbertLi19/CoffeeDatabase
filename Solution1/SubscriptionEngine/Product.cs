using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    /// <summary>
    /// Represents product.
    /// </summary>
    public abstract class Product
    {
        /// <summary>
        /// Gets the id.
        /// </summary>
        public Guid ID { get;}

        /// <summary>
        /// Gets the supplier guid.
        /// </summary>
        public Guid SupplierGuid { get;}

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Product"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="supplierGuid">The supplier guid.</param>
        public Product(string name, Guid supplierGuid) {
            this.ID = Guid.NewGuid();
            this.SupplierGuid = supplierGuid;
            this.Name = name;
        }
    }
}
