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

        public Product(string name) {
            this.ID = Guid.NewGuid();
            this.SupplierGuid = Guid.NewGuid();
            this.Name = name;
        }
    }
}
