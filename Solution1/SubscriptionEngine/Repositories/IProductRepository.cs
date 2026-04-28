using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface IProductRepository
    {
        void Add(Product product);

        Product GetByID(Guid id);

        List<Product> GetAll();

        List<CoffeeProduct> GetCoffeeProducts();
    }
}
