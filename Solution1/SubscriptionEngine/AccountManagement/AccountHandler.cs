// <copyright file="AccountHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.AccountManagement
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Repositories;

    public class AccountHandler
    {
        private IUserRepository userRepository;

        private IActivityLogRepository activityLogRepository;

        public AccountHandler(IUserRepository userRepository, IActivityLogRepository activityLogRepository)
        {
            this.userRepository = userRepository;
            this.activityLogRepository = activityLogRepository;
        }

        public User Register(RegistrationRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
