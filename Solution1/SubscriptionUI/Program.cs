// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionUI
{
    using SubscriptionEngine;
    using SubscriptionEngine.AccountManagement;
    using SubscriptionEngine.Authentication;
    using SubscriptionEngine.Discounts;
    using SubscriptionEngine.Products;
    using SubscriptionEngine.Repositories;
    using SubscriptionEngine.Subscriptions;

    /// <summary>
    /// Represents program.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            WinFormsApplicationContext applicationContext = BuildApplicationContext();
            Application.Run(new MainForm(applicationContext));
        }

        /// <summary>
        /// Executes the build application context operation.
        /// </summary>
        /// <returns>The result of the build application context operation.</returns>
        private static WinFormsApplicationContext BuildApplicationContext()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            InMemoryProductRepository productRepository = new InMemoryProductRepository();
            InMemorySubscriptionRepository subscriptionRepository = new InMemorySubscriptionRepository();
            InMemoryPricingRuleRepository pricingRuleRepository = new InMemoryPricingRuleRepository();
            ThirdPartyAuthenticator authenticator = new ThirdPartyAuthenticator();
            AuthenticationHandler authenticationHandler = new AuthenticationHandler(authenticator, userRepository);
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository, authenticator);
            ProductHandler productHandler = new ProductHandler(productRepository, activityLogRepository);
            SubscriptionHandler subscriptionHandler = new SubscriptionHandler(subscriptionRepository, activityLogRepository, productRepository);
            ActivityLogHandler activityLogHandler = new ActivityLogHandler(activityLogRepository);
            PricingRuleHandler pricingRuleHandler = new PricingRuleHandler(pricingRuleRepository, activityLogRepository);

            return new WinFormsApplicationContext(accountHandler, authenticationHandler, productHandler, subscriptionHandler, activityLogHandler, pricingRuleHandler);
        }
    }
}