using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Repositories;

namespace SubscriptionTests
{
    /// <summary>
    /// Represents admin activity log tests.
    /// </summary>
    public class AdminActivityLogTests
    {
        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private InMemoryActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the activity log handler.
        /// </summary>
        private ActivityLogHandler activityLogHandler;

        /// <summary>
        /// Stores the system administrator.
        /// </summary>
        private SystemAdministrator systemAdministrator;

        /// <summary>
        /// Stores the customer.
        /// </summary>
        private Customer customer;

        /// <summary>
        /// Stores the supplier.
        /// </summary>
        private Supplier supplier;

        /// <summary>
        /// Executes the setup operation.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            activityLogRepository = new InMemoryActivityLogRepository();
            activityLogHandler = new ActivityLogHandler(activityLogRepository);
            systemAdministrator = new SystemAdministrator("System Administrator", new DateTime(2000, 1, 1), "systemadministrator@gmail.com", "fakeaddress", "fakecard");
            customer = new Customer("Customer", new DateTime(2000, 1, 1), "customer@gmail.com", "fakeaddress", "fakecard");
            supplier = new Supplier("Supplier", new DateTime(2000, 1, 1), "supplier@gmail.com", "fakeaddress", "fakecard");
        }

        /// <summary>
        /// Executes the normal case admin view all operation.
        /// </summary>
        [Test]
        public void NormalCaseAdminViewAll()
        {
            activityLogRepository.Add(new ActivityLogEntry(
                Guid.NewGuid(),
                customer.ID,
                customer.Email,
                "Create Subscription",
                DateTime.Now,
                "Customer created subscription."));

            activityLogRepository.Add(new ActivityLogEntry(
                Guid.NewGuid(),
                supplier.ID,
                supplier.Email,
                "Add CoffeeProduct",
                DateTime.Now,
                "Added Coffee Product."));

            List<ActivityLogEntry> logs = activityLogHandler.GetAll(systemAdministrator);
            Assert.That(logs.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// Executes the exceptioanl case customer view all operation.
        /// </summary>
        [Test]
        public void ExceptioanlCaseCustomerViewAll()
        {
            activityLogRepository.Add(new ActivityLogEntry(
                Guid.NewGuid(),
                customer.ID,
                customer.Email,
                "Create Subscription",
                DateTime.Now,
                "Customer created subscription."));

            activityLogRepository.Add(new ActivityLogEntry(
                Guid.NewGuid(),
                supplier.ID,
                supplier.Email,
                "Add CoffeeProduct",
                DateTime.Now,
                "Added Coffee Product."));

            Assert.Throws<Exception>(() => activityLogHandler.GetAll(customer));
        }
    }
}
