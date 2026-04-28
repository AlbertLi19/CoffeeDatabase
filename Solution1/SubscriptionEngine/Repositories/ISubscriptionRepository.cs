using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface ISubscriptionRepository
    {

        public void Add(Subscription subscription);

        public Subscription GetSubscriptionByID(Guid subscriptionID);

        List<Subscription> GetAll();

        List<Subscription> GetByCustomerID(Guid customerID);
    }
}
