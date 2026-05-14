// <copyright file="PricingRuleTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionTests
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using NUnit.Framework;
    using SubscriptionEngine;
    using SubscriptionEngine.Discounts;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Represents pricing rule tests.
    /// </summary>
    public class PricingRuleTests
    {
        /// <summary>
        /// Stores the pricing rule repository.
        /// </summary>
        private InMemoryPricingRuleRepository pricingRuleRepository;

        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private InMemoryActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the pricing rule handler.
        /// </summary>
        private PricingRuleHandler pricingRuleHandler;

        /// <summary>
        /// Stores the subscription manager.
        /// </summary>
        private SubscriptionManager subscriptionManager;

        /// <summary>
        /// Executes the setup operation.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            this.pricingRuleRepository = new InMemoryPricingRuleRepository();
            this.activityLogRepository = new InMemoryActivityLogRepository();
            this.pricingRuleHandler = new PricingRuleHandler(this.pricingRuleRepository, this.activityLogRepository);
            this.subscriptionManager = new SubscriptionManager("Subscription Manager", new DateTime(2000, 1, 1), "submanager@gmail.com", "fakeaddress", "fakecard");
        }

        /// <summary>
        /// Executes the normal case sub manager operation.
        /// </summary>
        [Test]
        public void NormalCaseSubManager()
        {
            AddPricingRule ruleRequest = new AddPricingRule
            {
                Name = "Test Discount",
                DiscountPercentage = 20.0,
                StartDate = DateTime.MinValue,
                EndDate = DateTime.MinValue,
            };

            IPricingRule rule = this.pricingRuleHandler.AddPricingRule(this.subscriptionManager, ruleRequest);
            Assert.That(rule.Name, Is.EqualTo("Test Discount"));
            Assert.That(rule.DiscountPercent, Is.EqualTo(20.0));
            Assert.That(this.pricingRuleRepository.GetAll().Count, Is.EqualTo(1));
        }

        /// <summary>
        /// Executes the exceptional case customer attempt operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseCustomerAttempt()
        {
            AddPricingRule ruleRequest = new AddPricingRule
            {
                Name = "Test Discount",
                DiscountPercentage = 20.0,
                StartDate = DateTime.MinValue,
                EndDate = DateTime.MinValue,
            };

            Customer customer = new Customer("Test customer", new DateTime(2000, 1, 1), "customer@gmail.com", "testaddress", "fakepayment");

            Assert.Throws<Exception>(() => this.pricingRuleHandler.AddPricingRule(customer, ruleRequest));
        }

        /// <summary>
        /// Executes the normal case activity log operation.
        /// </summary>
        [Test]
        public void NormalCaseActivityLog()
        {
            AddPricingRule ruleRequest = new AddPricingRule
            {
                Name = "Test Discount",
                DiscountPercentage = 20.0,
                StartDate = DateTime.MinValue,
                EndDate = DateTime.MinValue,
            };

            IPricingRule rule = this.pricingRuleHandler.AddPricingRule(this.subscriptionManager, ruleRequest);
            List<ActivityLogEntry> logs = this.activityLogRepository.GetByUserID(this.subscriptionManager.ID);
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Added pricing rule"));
        }
    }
}
