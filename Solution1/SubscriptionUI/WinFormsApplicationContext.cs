using SubscriptionEngine;
using SubscriptionEngine.AccountManagement;
using SubscriptionEngine.Authentication;
using SubscriptionEngine.Discounts;
using SubscriptionEngine.Products;
using SubscriptionEngine.Subscriptions;
using System;
using System.Collections.Generic;
using System.Text;


namespace SubscriptionUI
{
    public class WinFormsApplicationContext
    {
        public WinFormsApplicationContext(AccountHandler accountHandler,
            AuthenticationHandler authenticationHandler,
            ProductHandler productHandler,
            SubscriptionHandler subscriptionHandler,
            ActivityLogHandler activityLogHandler,
            PricingRuleHandler pricingRuleHandler)
        {
            this.AccountHandler = accountHandler;
            this.AuthenticationHandler = authenticationHandler;
            this.ProductHandler = productHandler;
            this.SubscriptionHandler = subscriptionHandler;
            this.ActivityLogHandler = activityLogHandler;
            this.PricingRuleHandler = pricingRuleHandler;
        }

        public SubscriptionHandler SubscriptionHandler { get; }

        public AccountHandler AccountHandler { get; }

        public AuthenticationHandler AuthenticationHandler { get; }

        public ProductHandler ProductHandler { get; }

        public User? CurrentUser { get; set; }

        public ActivityLogHandler ActivityLogHandler { get; set; }

        public PricingRuleHandler PricingRuleHandler { get; set; }
    }
}
