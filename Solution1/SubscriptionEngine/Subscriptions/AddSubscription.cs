using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Subscriptions
{
    public class AddSubscription
    {

        public CoffeeSelectionStrategy SelectionStrategy { get; set; }

        public int BagSize { get; set; }

        public DeliveryFrequency DeliveryFrequency { get; set; }

        public DateTime StartDate { get; set; }
    }
}
