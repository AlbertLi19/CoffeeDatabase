// <copyright file="InMemoryProductRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents in memory product repository.
    /// </summary>
    public class InMemoryProductRepository : IProductRepository
    {
        /// <summary>
        /// Stores the products.
        /// </summary>
        private List<Product> products = new List<Product>();

        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="product">The product.</param>
        public void Add(Product product)
        {
            if (product == null)
            {
                throw new Exception("Product cannot be null.");
            }

            this.products.Add(product);
        }

        /// <summary>
        /// Executes the get by id operation.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The result of the get by id operation.</returns>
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

        /// <summary>
        /// Executes the get all operation.
        /// </summary>
        /// <returns>The result of the get all operation.</returns>
        public List<Product> GetAll()
        {
            return this.products;
        }

        /// <summary>
        /// Executes the get coffee products operation.
        /// </summary>
        /// <returns>The result of the get coffee products operation.</returns>
        public List<CoffeeProduct> GetCoffeeProducts()
        {
            return this.products.OfType<CoffeeProduct>().ToList();
        }
    }
}
