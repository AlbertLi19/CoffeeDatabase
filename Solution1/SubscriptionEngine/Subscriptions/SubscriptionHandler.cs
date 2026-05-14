// <copyright file="SubscriptionHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Subscriptions
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Represents subscription handler.
    /// </summary>
    public class SubscriptionHandler
    {
        /// <summary>
        /// Stores the subscription repository.
        /// </summary>
        private ISubscriptionRepository subscriptionRepository;

        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private IActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the product repository.
        /// </summary>
        private IProductRepository productRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriptionHandler"/> class.
        /// </summary>
        /// <param name="subscriptionRepository">The subscription repository.</param>
        /// <param name="activityLogRepository">The activity log repository.</param>
        /// <param name="productRepository">The product repository.</param>
        public SubscriptionHandler(ISubscriptionRepository subscriptionRepository, IActivityLogRepository activityLogRepository, IProductRepository productRepository)
        {
            this.subscriptionRepository = subscriptionRepository;
            this.activityLogRepository = activityLogRepository;
            this.productRepository = productRepository;
        }

        /// <summary>
        /// Executes the add subscription operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="request">The request.</param>
        /// <returns>The result of the add subscription operation.</returns>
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
            this.subscriptionRepository.Add(subscription);
            this.AddLog(user, "Subscription Created", $"Added Subscription");
            return subscription;
        }

        /// <summary>
        /// Executes the get subscriptions for user operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The result of the get subscriptions for user operation.</returns>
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

            return this.subscriptionRepository.GetByCustomerID(user.ID);
        }

        /// <summary>
        /// Executes the modify subscription operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="modifySubscription">The modify subscription.</param>
        /// <returns>The result of the modify subscription operation.</returns>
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

            this.ValidateModifySubscription(modifySubscription);

            Subscription subscription = this.subscriptionRepository.GetBySubscriptionID(modifySubscription.SubscriptionID);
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

        /// <summary>
        /// Executes the validate modify subscription operation.
        /// </summary>
        /// <param name="modifySubscription">The modify subscription.</param>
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

        /// <summary>
        /// Executes the add log operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="activity">The activity.</param>
        /// <param name="description">The description.</param>
        private void AddLog(User user, string activity, string description)
        {
            ActivityLogEntry logEntry = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, activity, DateTime.Now, description);
            this.activityLogRepository.Add(logEntry);
        }

        /// <summary>
        /// Executes the validate add subscription operation.
        /// </summary>
        /// <param name="request">The request.</param>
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
    }
}
