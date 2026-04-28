using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Repositories;
using SubscriptionEngine.Subscriptions;

namespace SubscriptionTests
{
    public class SubscriptionTests
    {
        private InMemorySubscriptionRepository subscriptionRepository;

        private InMemoryActivityLogRepository activityLogRepository;

        private InMemoryProductRepository productRepository;

        private SubscriptionHandler subscriptionHandler;

        private Customer customer;

        private Supplier supplier;

        private CoffeeProduct coffeeProduct;

        [SetUp]
        public void Setup()
        {
            subscriptionRepository = new InMemorySubscriptionRepository();
            activityLogRepository = new InMemoryActivityLogRepository();
            productRepository = new InMemoryProductRepository();
            subscriptionHandler = new SubscriptionHandler(subscriptionRepository, activityLogRepository, productRepository);
            customer = new Customer(Guid.NewGuid(), "Test Customer", new DateTime(2000, 1, 1), "test@example.com", "address", "paymentinfo");
            supplier = new Supplier(Guid.NewGuid(), "Test Supplier", new DateTime(2000, 1, 1), "supplier@example.com", "address", "paymentinfo");

            coffeeProduct = new CoffeeProduct(supplier.ID, "Test Coffee", "Origin", SubscriptionEngine.Products.RoastType.Medium, new List<string> { "Nutty", "Hazelnut"}, new List<int> { 16, 24 }, 15.5);
        }

        [Test]
        public void NormalCaseAddSubscription()
        {
            Guid productID = Guid.NewGuid();
            productRepository.Add(coffeeProduct);
            AddSubscription request = new AddSubscription
            {
                ProductID = productID,
                SelectionStrategy = CoffeeSelectionStrategy.Recommendation,
                BagSize = 16,
                DeliveryFrequency = DeliveryFrequency.Monthly,
                StartDate = DateTime.UtcNow
            };
            Subscription subscription = subscriptionHandler.CreateSubscription(customer, request);
            Assert.That(subscription, Is.Not.Null);
            Assert.That(subscription.CustomerID, Is.EqualTo(customer.ID));
            Assert.That(subscription.ProductID, Is.EqualTo(productID));
            Assert.That(subscription.SelectionStrategy, Is.EqualTo(CoffeeSelectionStrategy.Recommendation));
            Assert.That(subscription.BagSize, Is.EqualTo(16));
            Assert.That(subscription.DeliveryFrequency, Is.EqualTo(DeliveryFrequency.Monthly));
            Assert.That(subscription.IsActive, Is.True);
        }

        [Test]
        public void ExceptionalCaseSupplierAddSubscription()
        {
            Guid productID = Guid.NewGuid();
            productRepository.Add(coffeeProduct);
            AddSubscription request = new AddSubscription
            {
                ProductID = productID,
                SelectionStrategy = CoffeeSelectionStrategy.Recommendation,
                BagSize = 16,
                DeliveryFrequency = DeliveryFrequency.Monthly,
                StartDate = DateTime.UtcNow
            };
            Assert.Throws<Exception>(() => subscriptionHandler.CreateSubscription(supplier, request));
        }

        [Test]
        public void NormalCaseAddSubscriptionActivityLog()
        {
            Guid productID = Guid.NewGuid();
            productRepository.Add(coffeeProduct);
            AddSubscription request = new AddSubscription
            {
                ProductID = productID,
                SelectionStrategy = CoffeeSelectionStrategy.Recommendation,
                BagSize = 16,
                DeliveryFrequency = DeliveryFrequency.Monthly,
                StartDate = DateTime.UtcNow
            };
            Subscription subscription = subscriptionHandler.CreateSubscription(customer, request);
            List<ActivityLogEntry> logs = activityLogRepository.GetByUserID(customer.ID);
            Assert.That(logs.Count, Is.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Subscription Created"));
        }
    }
}
