using SubscriptionEngine.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Subscriptions
{
    public class SubscriptionHandler
    {
        private ISubscriptionRepository subscriptionRepository;

        private IActivityLogRepository activityLogRepository;

        private IProductRepository productRepository;

        public SubscriptionHandler(ISubscriptionRepository subscriptionRepository, IActivityLogRepository activityLogRepository, IProductRepository productRepository)
        {
            this.subscriptionRepository = subscriptionRepository;
            this.activityLogRepository = activityLogRepository;
            this.productRepository = productRepository;
        }

        public Subscription CreateSubscription(User user, AddSubscription request)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null");
            }

            if (request == null)
            {
                throw new Exception("request cannot be null");
            }

            if (user.Role != UserRole.Customer)
            {
                throw new Exception("only customers can create subscriptions");
            }

            this.ValidateCreateSubscription(request);
            Subscription subscription = new Subscription(
                Guid.NewGuid,
                user.ID,
                request.ProductID,
                request.SelectionStrategy,
                request.BagSize,
                request.DeliveryFrequency,
                request.StartDate);
        }

        private void ValidateCreateSubscription(AddSubscription request)
        {
            throw new NotImplementedException();
        }
    }
}
