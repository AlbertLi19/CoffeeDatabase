// <copyright file="WinFormsApplicationContext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionUI
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine;
    using SubscriptionEngine.AccountManagement;
    using SubscriptionEngine.Authentication;
    using SubscriptionEngine.Discounts;
    using SubscriptionEngine.Products;
    using SubscriptionEngine.Subscriptions;

    /// <summary>
    /// Represents win forms application context.
    /// </summary>
    public class WinFormsApplicationContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WinFormsApplicationContext"/> class.
        /// </summary>
        /// <param name="accountHandler">The account handler.</param>
        /// <param name="authenticationHandler">The authentication handler.</param>
        /// <param name="productHandler">The product handler.</param>
        /// <param name="subscriptionHandler">The subscription handler.</param>
        /// <param name="activityLogHandler">The activity log handler.</param>
        /// <param name="pricingRuleHandler">The pricing rule handler.</param>
        public WinFormsApplicationContext(
            AccountHandler accountHandler,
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

        /// <summary>
        /// Gets the subscription handler.
        /// </summary>
        public SubscriptionHandler SubscriptionHandler { get; }

        /// <summary>
        /// Gets the account handler.
        /// </summary>
        public AccountHandler AccountHandler { get; }

        /// <summary>
        /// Gets the authentication handler.
        /// </summary>
        public AuthenticationHandler AuthenticationHandler { get; }

        /// <summary>
        /// Gets the product handler.
        /// </summary>
        public ProductHandler ProductHandler { get; }

        /// <summary>
        /// Gets or sets the current user.
        /// </summary>
        public User? CurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the activity log handler.
        /// </summary>
        public ActivityLogHandler ActivityLogHandler { get; set; }

        /// <summary>
        /// Gets or sets the pricing rule handler.
        /// </summary>
        public PricingRuleHandler PricingRuleHandler { get; set; }
    }
}
