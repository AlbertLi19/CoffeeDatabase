using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface ISubscriptionRepository
    {

        public void Add(Subscription subscription);

        List<Subscription> GetAll();

        List<Subscription> GetByCustomerID(Guid customerID);

        public Subscription GetBySubscriptionID(Guid subscriptionID);
    }
}
