// <copyright file="SubscriptionTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionTests
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using NUnit.Framework;
    using SubscriptionEngine;
    using SubscriptionEngine.Repositories;
    using SubscriptionEngine.Subscriptions;

    /// <summary>
    /// Represents subscription tests.
    /// </summary>
    public class SubscriptionTests
    {
        /// <summary>
        /// Stores the subscription repository.
        /// </summary>
        private InMemorySubscriptionRepository subscriptionRepository;

        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private InMemoryActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the product repository.
        /// </summary>
        private InMemoryProductRepository productRepository;

        /// <summary>
        /// Stores the subscription handler.
        /// </summary>
        private SubscriptionHandler subscriptionHandler;

        /// <summary>
        /// Stores the customer.
        /// </summary>
        private Customer customer;

        /// <summary>
        /// Stores the supplier.
        /// </summary>
        private Supplier supplier;

        /// <summary>
        /// Stores the coffee product.
        /// </summary>
        private CoffeeProduct coffeeProduct;

        /// <summary>
        /// Stores the request.
        /// </summary>
        private AddSubscription request;

        /// <summary>
        /// Executes the setup operation.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            this.subscriptionRepository = new InMemorySubscriptionRepository();
            this.activityLogRepository = new InMemoryActivityLogRepository();
            this.productRepository = new InMemoryProductRepository();
            this.subscriptionHandler = new SubscriptionHandler(this.subscriptionRepository, this.activityLogRepository, this.productRepository);
            this.customer = new Customer("Test Customer", new DateTime(2000, 1, 1), "test@example.com", "address", "paymentinfo");
            this.supplier = new Supplier("Test Supplier", new DateTime(2000, 1, 1), "supplier@example.com", "address", "paymentinfo");

            this.coffeeProduct = new CoffeeProduct(this.supplier.ID, "Test Coffee", "Origin", SubscriptionEngine.Products.RoastType.Medium, new List<string> { "Nutty", "Hazelnut" }, new List<int> { 16, 24 }, 15.5);
            this.request = new AddSubscription
            {
                SelectionStrategy = CoffeeSelectionStrategy.Recommendation,
                BagSize = 16,
                DeliveryFrequency = DeliveryFrequency.Monthly,
                StartDate = DateTime.Now,
            };
        }

        /// <summary>
        /// Executes the normal case add subscription operation.
        /// </summary>
        [Test]
        public void NormalCaseAddSubscription()
        {
            Subscription subscription = this.subscriptionHandler.AddSubscription(this.customer, this.request);
            Assert.That(subscription, Is.Not.Null);
            Assert.That(subscription.CustomerID, Is.EqualTo(this.customer.ID));
            Assert.That(subscription.SelectionStrategy, Is.EqualTo(CoffeeSelectionStrategy.Recommendation));
            Assert.That(subscription.BagSize, Is.EqualTo(16));
            Assert.That(subscription.DeliveryFrequency, Is.EqualTo(DeliveryFrequency.Monthly));
            Assert.That(subscription.IsActive, Is.True);
        }

        /// <summary>
        /// Executes the exceptional case supplier add subscription operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseSupplierAddSubscription()
        {
            Assert.Throws<Exception>(() => this.subscriptionHandler.AddSubscription(this.supplier, this.request));
        }

        /// <summary>
        /// Executes the normal case add subscription activity log operation.
        /// </summary>
        [Test]
        public void NormalCaseAddSubscriptionActivityLog()
        {
            Subscription subscription = this.subscriptionHandler.AddSubscription(this.customer, this.request);
            List<ActivityLogEntry> logs = this.activityLogRepository.GetByUserID(this.customer.ID);
            Assert.That(logs.Count, Is.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Subscription Created"));
        }

        /// <summary>
        /// Executes the normal case modify subscription operation.
        /// </summary>
        [Test]
        public void NormalCaseModifySubscription()
        {
            Subscription subscription = this.subscriptionHandler.AddSubscription(this.customer, this.request);
            ModifySubscription modifySubscription = new ModifySubscription
            {
                SubscriptionID = subscription.ID,
                CoffeeSelectionStrategy = CoffeeSelectionStrategy.Mix,
                BagSize = 24,
                DeliveryFrequency = DeliveryFrequency.Biweekly,
                IsActive = false,
            };
            this.subscriptionHandler.ModifySubscription(this.customer, modifySubscription);
            Subscription modifiedSubscription = this.subscriptionRepository.GetBySubscriptionID(subscription.ID);
            Assert.That(modifiedSubscription, Is.Not.Null);
            Assert.That(modifiedSubscription.ID, Is.EqualTo(subscription.ID));
            Assert.That(modifiedSubscription.CustomerID, Is.EqualTo(this.customer.ID));
            Assert.That(modifiedSubscription.SelectionStrategy, Is.EqualTo(CoffeeSelectionStrategy.Mix));
            Assert.That(modifiedSubscription.BagSize, Is.EqualTo(24));
            Assert.That(modifiedSubscription.DeliveryFrequency, Is.EqualTo(DeliveryFrequency.Biweekly));
            Assert.That(modifiedSubscription.IsActive, Is.False);
        }

        /// <summary>
        /// Executes the exceptional case other user modify subscription operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseOtherUserModifySubscription()
        {
            Subscription subscription = this.subscriptionHandler.AddSubscription(this.customer, this.request);
            ModifySubscription modifySubscription = new ModifySubscription
            {
                SubscriptionID = subscription.ID,
                CoffeeSelectionStrategy = CoffeeSelectionStrategy.Mix,
                BagSize = 24,
                DeliveryFrequency = DeliveryFrequency.Biweekly,
                IsActive = false,
            };
            Customer otherCustomer = new Customer("Other Customer", new DateTime(2000, 1, 1), "other@example.com", "fakeaddress", "fakecard");
            Assert.Throws<Exception>(() => this.subscriptionHandler.ModifySubscription(otherCustomer, modifySubscription));
        }

        /// <summary>
        /// Executes the normal case modify subscription activity log operation.
        /// </summary>
        [Test]
        public void NormalCaseModifySubscriptionActivityLog()
        {
            Subscription subscription = this.subscriptionHandler.AddSubscription(this.customer, this.request);
            ModifySubscription modifySubscription = new ModifySubscription
            {
                SubscriptionID = subscription.ID,
                CoffeeSelectionStrategy = CoffeeSelectionStrategy.Mix,
                BagSize = 24,
                DeliveryFrequency = DeliveryFrequency.Biweekly,
                IsActive = false,
            };
            this.subscriptionHandler.ModifySubscription(this.customer, modifySubscription);
            List<ActivityLogEntry> logs = this.activityLogRepository.GetByUserID(this.customer.ID);
            Assert.That(logs.Count, Is.EqualTo(2));
            Assert.That(logs[1].Activity, Is.EqualTo("Subscription Modified"));
        }
    }
}
