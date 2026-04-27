using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public class InMemoryPricingRuleRepository : IPricingRuleRepository
    {
        private List<IPricingRule> pricingRules = new List<IPricingRule>();

        public void Add(IPricingRule pricingRule)
        {
            pricingRules.Add(pricingRule);
        }

        public List<IPricingRule> GetAll() { return pricingRules; }
    }
}
