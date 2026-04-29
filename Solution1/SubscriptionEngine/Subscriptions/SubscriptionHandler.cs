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
                user.ID,
                request.SelectionStrategy,
                request.BagSize,
                request.DeliveryFrequency,
                request.StartDate);
            subscriptionRepository.Add(subscription);
            this.AddLog(user, "Subscription Created", $"Added Subscription");
            return subscription;
        }

        public void ModifySubscription(User user, ModifySubscription modifySubscription)
        {
            throw new NotImplementedException();
        }

        private void AddLog(User user, string activity, string description)
        {
            ActivityLogEntry logEntry = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, activity, DateTime.Now, description);
            this.activityLogRepository.Add(logEntry);
        }

        private void ValidateCreateSubscription(AddSubscription request)
        {
            if (request == null)
            {
                throw new Exception("request cannot be null");
            }

            if (request.StartDate < DateTime.Today)
            {
                throw new Exception("start date cannot be in the past");
            }

            if (request.BagSize <= 0)
            {
                throw new Exception("bag size must be greater than 0");
            }

            if (!Enum.IsDefined(typeof(CoffeeSelectionStrategy), request.SelectionStrategy))
            {
                throw new Exception("invalid selection strategy");
            }

            if (!Enum.IsDefined(typeof(DeliveryFrequency), request.DeliveryFrequency))
            {
                throw new Exception("invalid delivery frequency");
            }
        }
    }
}
