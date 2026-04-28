using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class Subscription
    {
        public Guid ID { get; }

        public Guid UserID { get; }

         public Guid? ProductID { get; private set; }

        public int Size {  get; private set; }

        public string DeliveryFrequency { get; private set; }

        public DateTime StartTime { get; private set; }
    }
}
