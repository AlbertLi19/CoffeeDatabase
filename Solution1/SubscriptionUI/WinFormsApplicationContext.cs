using SubscriptionEngine.AccountManagement;
using System;
using System.Collections.Generic;
using System.Text;


namespace SubscriptionUI
{
    public class WinFormsApplicationContext
    {
        public WinFormsApplicationContext(AccountHandler accountHandler)
        {
            this.AccountHandler = accountHandler;
        }

        public AccountHandler AccountHandler { get; }
    }
}
