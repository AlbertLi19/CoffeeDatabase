using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public abstract class Product
    {
        public Guid ID { get;}

        public Guid SupplierGuid { get;}

        public string Name { get; private set; }

        public Product(string name, Guid supplierGuid) {
            this.ID = Guid.NewGuid();
            this.SupplierGuid = supplierGuid;
            this.Name = name;
        }
    }
}
