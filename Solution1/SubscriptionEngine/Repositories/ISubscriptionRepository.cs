// <copyright file="ISubscriptionRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for subscription repository.
    /// </summary>
    public interface ISubscriptionRepository
    {
        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="subscription">The subscription.</param>
        public void Add(Subscription subscription);

        /// <summary>
        /// Gets all subscriptions.
        /// </summary>
        /// <returns>All subscriptions in the repository.</returns>
        List<Subscription> GetAll();

        /// <summary>
        /// Gets subscriptions for a customer.
        /// </summary>
        /// <param name="customerID">The customer identifier.</param>
        /// <returns>The subscriptions for the customer.</returns>
        List<Subscription> GetByCustomerID(Guid customerID);

        /// <summary>
        /// Executes the get by subscription id operation.
        /// </summary>
        /// <param name="subscriptionID">The subscription id.</param>
        /// <returns>The result of the get by subscription id operation.</returns>
        public Subscription GetBySubscriptionID(Guid subscriptionID);
    }
}
