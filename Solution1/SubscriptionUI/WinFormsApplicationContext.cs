using SubscriptionEngine;
using SubscriptionEngine.AccountManagement;
using SubscriptionEngine.Authentication;
using SubscriptionEngine.Products;
using System;
using System.Collections.Generic;
using System.Text;


namespace SubscriptionUI
{
    public class WinFormsApplicationContext
    {
        public WinFormsApplicationContext(AccountHandler accountHandler, AuthenticationHandler authenticationHandler, ProductHandler productHandler)
        {
            this.AccountHandler = accountHandler;
            this.AuthenticationHandler = authenticationHandler;
            this.ProductHandler = productHandler;
        }

        public AccountHandler AccountHandler { get; }

        public AuthenticationHandler AuthenticationHandler { get; }

        public ProductHandler ProductHandler { get; }

        public User? CurrentUser { get; set; }
    }
}
