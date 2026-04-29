using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Subscriptions
{
    public class ModifySubscription
    {
        public Guid SubscriptionID { get; set; }

        public CoffeeSelectionStrategy CoffeeSelectionStrategy { get; set; }

        public int BagSize { get; set; }

        public DeliveryFrequency DeliveryFrequency { get; set; }

        public bool IsActive { get; set; }
    }
}
