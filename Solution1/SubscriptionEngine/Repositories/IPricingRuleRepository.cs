// <copyright file="IPricingRuleRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for pricing rule repository.
    /// </summary>
    public interface IPricingRuleRepository
    {
        /// <summary>
        /// Adds a pricing rule to the repository.
        /// </summary>
        /// <param name="pricingRule">The pricing rule to add.</param>
        void Add(IPricingRule pricingRule);

        /// <summary>
        /// Gets all pricing rules.
        /// </summary>
        /// <returns>All pricing rules in the repository.</returns>
        List<IPricingRule> GetAll();
    }
}
