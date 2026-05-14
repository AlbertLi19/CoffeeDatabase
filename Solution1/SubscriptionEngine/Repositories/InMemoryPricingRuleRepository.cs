// <copyright file="InMemoryPricingRuleRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents in memory pricing rule repository.
    /// </summary>
    public class InMemoryPricingRuleRepository : IPricingRuleRepository
    {
        /// <summary>
        /// Stores the pricing rules.
        /// </summary>
        private List<IPricingRule> pricingRules = new List<IPricingRule>();

        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="pricingRule">The pricing rule.</param>
        public void Add(IPricingRule pricingRule)
        {
            this.pricingRules.Add(pricingRule);
        }

        /// <summary>
        /// Executes the get all operation.
        /// </summary>
        /// <returns>The result of the get all operation.</returns>
        public List<IPricingRule> GetAll()
        {
            return this.pricingRules;
        }
    }
}
