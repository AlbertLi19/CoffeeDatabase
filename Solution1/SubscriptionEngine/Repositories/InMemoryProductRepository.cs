using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private List<Product> products = new List<Product>();

        public void Add(Product product)
        {
            if (product == null)
            {
                throw new Exception("Product cannot be null.");
            }

            products.Add(product);
        }

        public Product GetByID(Guid id)
        {
            try
            {
                return this.products.SingleOrDefault(p => p.ID == id) ?? throw new Exception($"Product with ID {id} not found.");
            }
            catch
            {
                return null;
            }
        }

        public List<Product> GetAll()
        {
            return products;
        }

        public List<CoffeeProduct> GetCoffeeProducts()
        {
            return products.OfType<CoffeeProduct>().ToList();
        }
    }
}
