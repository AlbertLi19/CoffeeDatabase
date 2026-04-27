using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface IPricingRuleRepository
    {
        void Add(IPricingRule pricingRule);

        List<IPricingRule> GetAll();
    }
}
