using SubscriptionEngine.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Discounts
{
    public class PricingRuleHandler
    {
        private IPricingRuleRepository pricingRuleRepository;

        private IActivityLogRepository activityLogRepository;

        public PricingRuleHandler(IPricingRuleRepository pricingRuleRepository, IActivityLogRepository activityLogRepository)
        {
            this.pricingRuleRepository = pricingRuleRepository;
            this.activityLogRepository = activityLogRepository;
        }

        public List<IPricingRule> GetPricingRules()
        {
            return this.pricingRuleRepository.GetAll();
        }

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

        private IPricingRule CreatePricingRule(AddPricingRule pricingRuleRequest)
        {
            PercentageDiscountRule percentageDiscountRule = new PercentageDiscountRule(
                pricingRuleRequest.Name,
                pricingRuleRequest.DiscountPercentage,
                pricingRuleRequest.StartDate,
                pricingRuleRequest.EndDate);

            return percentageDiscountRule;
        }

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
