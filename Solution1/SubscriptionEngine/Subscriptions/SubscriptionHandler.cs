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

        public Subscription AddSubscription(User user, AddSubscription request)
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

            this.ValidateAddSubscription(request);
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

        public Subscription ModifySubscription(User user, ModifySubscription modifySubscription)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null");
            }

            if (modifySubscription == null)
            {
                throw new Exception("modifySubscription cannot be null");
            }

            if (user.Role != UserRole.Customer)
            {
                throw new Exception("only customers can modify subscriptions");
            }

            ValidateModifySubscription(modifySubscription);

            Subscription subscription = subscriptionRepository.GetBySubscriptionID(modifySubscription.SubscriptionID);
            if (user.ID != subscription.CustomerID)
            {
                throw new Exception("users can only modify their own subscriptions");
            }

            StringBuilder sb = new StringBuilder();

            if (subscription.SelectionStrategy != modifySubscription.CoffeeSelectionStrategy)
            {
                sb.AppendLine($"Selection Strategy changed from {subscription.SelectionStrategy} to {modifySubscription.CoffeeSelectionStrategy}");

                subscription.ChangeSelectionStrategy(modifySubscription.CoffeeSelectionStrategy);
            }

            if (subscription.BagSize != modifySubscription.BagSize)
            {
                sb.AppendLine($"Bag Size changed from {subscription.BagSize} to {modifySubscription.BagSize}");


                subscription.ChangeBagSize(modifySubscription.BagSize);
            }

            if (subscription.DeliveryFrequency != modifySubscription.DeliveryFrequency)
            {
                sb.AppendLine($"Delivery Frequency changed from {subscription.DeliveryFrequency} to {modifySubscription.DeliveryFrequency}");

                subscription.ChangeDeliveryFrequency(modifySubscription.DeliveryFrequency);
            }

            if (modifySubscription.IsActive && !subscription.IsActive)
            {
                sb.AppendLine("Subscription resumed");
                subscription.ResumeSubscription();
            }
            else if (!modifySubscription.IsActive && subscription.IsActive)
            {
                sb.AppendLine("SubscriptionPaused");
                subscription.PauseSubscription();
            }

            this.AddLog(user, "Subscription Modified", $"Modified Subscription with ID: {subscription.ID}\n{sb.ToString()}");

            return subscription;
        }

        private void ValidateModifySubscription(ModifySubscription modifySubscription)
        {
            if (modifySubscription.SubscriptionID == Guid.Empty)
            {
                throw new Exception("subscription ID cannot be empty");
            }

            if (!Enum.IsDefined(typeof(CoffeeSelectionStrategy), modifySubscription.CoffeeSelectionStrategy))
            {
                throw new Exception("invalid selection strategy");
            }

            if (modifySubscription.BagSize <= 0)
            {
                throw new Exception("bag size must be greater than 0");
            }

            if (!Enum.IsDefined(typeof(DeliveryFrequency), modifySubscription.DeliveryFrequency))
            {
                throw new Exception("invalid delivery frequency");
            }
        }

        private void AddLog(User user, string activity, string description)
        {
            ActivityLogEntry logEntry = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, activity, DateTime.Now, description);
            this.activityLogRepository.Add(logEntry);
        }

        private void ValidateAddSubscription(AddSubscription request)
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

        public List<Subscription> GetSubscriptionsForUser(User user)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null");
            }

            if (user.Role != UserRole.Customer)
            {
                throw new Exception("only customers have subscriptions");
            }

            return subscriptionRepository.GetByCustomerID(user.ID);
        }
    }
}
