// <copyright file="PricingRuleHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Discounts
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Pricing rule handler.
    /// </summary>
    public class PricingRuleHandler
    {
        /// <summary>
        /// Pricing rule repository.
        /// </summary>
        private IPricingRuleRepository pricingRuleRepository;

        /// <summary>
        /// Activity log repository.
        /// </summary>
        private IActivityLogRepository activityLogRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="PricingRuleHandler"/> class.
        /// </summary>
        /// <param name="pricingRuleRepository">Pricing rule repository.</param>
        /// <param name="activityLogRepository">Activity log repository.</param>
        public PricingRuleHandler(IPricingRuleRepository pricingRuleRepository, IActivityLogRepository activityLogRepository)
        {
            this.pricingRuleRepository = pricingRuleRepository;
            this.activityLogRepository = activityLogRepository;
        }

        /// <summary>
        /// Gets all pricing rules.
        /// </summary>
        /// <returns>Pricing rules as a list.</returns>
        public List<IPricingRule> GetPricingRules()
        {
            return this.pricingRuleRepository.GetAll();
        }

        /// <summary>
        /// Validate and add pricing rule.
        /// </summary>
        /// <param name="user">Current user.</param>
        /// <param name="pricingRuleRequest">Pricing rule request.</param>
        /// <returns>Pricing rule.</returns>
        /// <exception cref="Exception">Throws exception if user null, pricing request null, or user isn't subscription manager.</exception>
        public IPricingRule AddPricingRule(User user, AddPricingRule pricingRuleRequest)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null.");
            }

            if (pricingRuleRequest == null)
            {
                throw new Exception("pricing rule cannot be null.");
            }

            if (user.Role != UserRole.SubscriptionManager)
            {
                throw new Exception("User must be subscription manager to add pricing rule.");
            }

            this.ValidateAddPricingRule(pricingRuleRequest);

            IPricingRule newRule = this.CreatePricingRule(pricingRuleRequest);
            this.pricingRuleRepository.Add(newRule);
            this.AddLog(user, newRule);
            return newRule;
        }

        /// <summary>
        /// Executes the create pricing rule operation.
        /// </summary>
        /// <param name="pricingRuleRequest">The pricing rule request.</param>
        /// <returns>The result of the create pricing rule operation.</returns>
        private IPricingRule CreatePricingRule(AddPricingRule pricingRuleRequest)
        {
            PercentageDiscountRule percentageDiscountRule = new PercentageDiscountRule(
                pricingRuleRequest.Name,
                pricingRuleRequest.DiscountPercentage,
                pricingRuleRequest.StartDate,
                pricingRuleRequest.EndDate);

            return percentageDiscountRule;
        }

        /// <summary>
        /// Executes the validate add pricing rule operation.
        /// </summary>
        /// <param name="pricingRule">The pricing rule.</param>
        private void ValidateAddPricingRule(AddPricingRule pricingRule)
        {
            if (string.IsNullOrWhiteSpace(pricingRule.Name))
            {
                throw new Exception("Pricing rule must have name.");
            }

            if (pricingRule.DiscountPercentage <= 0 || pricingRule.DiscountPercentage >= 100)
            {
                throw new Exception("Discount must be between 0 and 100 non-inclusive.");
            }

            if (pricingRule.StartDate > pricingRule.EndDate)
            {
                throw new Exception("End date cannot be before start date.");
            }
        }

        /// <summary>
        /// Executes the add log operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="pricingRule">The pricing rule.</param>
        private void AddLog(User user, IPricingRule pricingRule)
        {
            ActivityLogEntry logEntry = new ActivityLogEntry(
                Guid.NewGuid(),
                user.ID,
                user.Email,
                "Added pricing rule",
                DateTime.Now,
                $"{user.Email} added pricing rule: {pricingRule.Name}");
            this.activityLogRepository.Add(logEntry);
        }
    }
}
