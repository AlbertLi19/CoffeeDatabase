// <copyright file="IProductRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for product repository.
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Adds a product to the repository.
        /// </summary>
        /// <param name="product">The product to add.</param>
        void Add(Product product);

        /// <summary>
        /// Gets a product by identifier.
        /// </summary>
        /// <param name="id">The product identifier.</param>
        /// <returns>The matching product.</returns>
        Product GetByID(Guid id);

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <returns>All products in the repository.</returns>
        List<Product> GetAll();

        /// <summary>
        /// Gets all coffee products.
        /// </summary>
        /// <returns>All coffee products in the repository.</returns>
        List<CoffeeProduct> GetCoffeeProducts();
    }
}
