// <copyright file="InMemorySubscriptionRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents in memory subscription repository.
    /// </summary>
    public class InMemorySubscriptionRepository : ISubscriptionRepository
    {
        /// <summary>
        /// Stores the subscriptions.
        /// </summary>
        private List<Subscription> subscriptions = new List<Subscription>();

        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="subscription">The subscription.</param>
        public void Add(Subscription subscription)
        {
            this.subscriptions.Add(subscription);
        }

        /// <summary>
        /// Executes the get by subscription id operation.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The result of the get by subscription id operation.</returns>
        public Subscription GetBySubscriptionID(Guid id)
        {
            try
            {
                return this.subscriptions.SingleOrDefault(s => s.ID == id) ?? throw new KeyNotFoundException($"Subscription with ID {id} not found.");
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
        public List<Subscription> GetAll()
        {
            return this.subscriptions;
        }

        /// <summary>
        /// Executes the get by customer id operation.
        /// </summary>
        /// <param name="customerID">The customer id.</param>
        /// <returns>The result of the get by customer id operation.</returns>
        public List<Subscription> GetByCustomerID(Guid customerID)
        {
            return this.subscriptions.Where(s => s.CustomerID == customerID).ToList();
        }
    }
}
