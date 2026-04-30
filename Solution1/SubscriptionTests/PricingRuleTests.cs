using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Discounts;
using SubscriptionEngine.Repositories;

namespace SubscriptionTests
{
    public class PricingRuleTests
    {
        private InMemoryPricingRuleRepository pricingRuleRepository;

        private InMemoryActivityLogRepository activityLogRepository;

        private PricingRuleHandler pricingRuleHandler;

        private SubscriptionManager subscriptionManager;

        [SetUp]
        public void Setup()
        {
            pricingRuleRepository = new InMemoryPricingRuleRepository();
            activityLogRepository = new InMemoryActivityLogRepository();
            pricingRuleHandler = new PricingRuleHandler(pricingRuleRepository, activityLogRepository);
            subscriptionManager = new SubscriptionManager("Subscription Manager", new DateTime(2000, 1, 1), "submanager@gmail.com", "fakeaddress", "fakecard");

        }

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

            IPricingRule rule = pricingRuleHandler.AddPricingRule(subscriptionManager, ruleRequest);
            Assert.That(rule.Name, Is.EqualTo("Test Discount"));
            Assert.That(rule.DiscountPercent, Is.EqualTo(20.0));
            Assert.That(pricingRuleRepository.GetAll().Count, Is.EqualTo(1));
        }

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

            Assert.Throws<Exception>(() => pricingRuleHandler.AddPricingRule(customer, ruleRequest));
        }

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

            IPricingRule rule = pricingRuleHandler.AddPricingRule(subscriptionManager, ruleRequest);
            List<ActivityLogEntry> logs = activityLogRepository.GetByUserID(subscriptionManager.ID);
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Added pricing rule"));
        }
    }
}
