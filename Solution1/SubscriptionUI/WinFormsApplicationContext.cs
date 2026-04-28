using SubscriptionEngine;
using SubscriptionEngine.AccountManagement;
using SubscriptionEngine.Authentication;
using System;
using System.Collections.Generic;
using System.Text;


namespace SubscriptionUI
{
    public class WinFormsApplicationContext
    {
        public WinFormsApplicationContext(AccountHandler accountHandler, AuthenticationHandler authenticationHandler)
        {
            this.AccountHandler = accountHandler;
            this.AuthenticationHandler = authenticationHandler;
        }

        public AccountHandler AccountHandler { get; }

        public AuthenticationHandler AuthenticationHandler { get; }

        public User? CurrentUser { get; set; }
    }
}
