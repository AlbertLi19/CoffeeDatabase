using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public class InMemorySubscriptionRepository : ISubscriptionRepository
    {
        private List<Subscription> subscriptions = new List<Subscription>();

        public void Add(Subscription subscription)
        {
            subscriptions.Add(subscription);
        }

        public Subscription GetBySubscriptionID(Guid id)
        {
            try
            {
                return this.subscriptions.SingleOrDefault(s => s.ID == id) ?? throw new KeyNotFoundException($"Subscription with ID {id} not found.");
            }
            catch
            {
                return null;
            }
        }

        public List<Subscription> GetAll()
        {
            return subscriptions;
        }

        public List<Subscription> GetByCustomerID(Guid customerID)
        {
            return subscriptions.Where(s => s.CustomerID == customerID).ToList();
        }
    }
}
