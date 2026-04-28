// <copyright file="AccountHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.AccountManagement
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Authentication;
    using SubscriptionEngine.Repositories;

    public class AccountHandler
    {
        private IUserRepository userRepository;

        private IActivityLogRepository activityLogRepository;

        private ThirdPartyAuthenticator authenticator;

        public AccountHandler(IUserRepository userRepository, IActivityLogRepository activityLogRepository, ThirdPartyAuthenticator authenticator)
        {
            this.userRepository = userRepository;
            this.activityLogRepository = activityLogRepository;
            this.authenticator = authenticator;
        }

        public User Register(RegistrationRequest request)
        {
            if (request == null)
            {
                return null;
            }

            // Validate request
            if (!this.ValidateRequest(request))
            {
                throw new Exception("Invalid request. All fields are required.");
            }

            // Check if email is already registered
            if (this.userRepository.GetByEmail(request.Email) != null)
            {
                throw new Exception("Email is already registered. Please use a different email.");
            }

            User user = this.CreateUser(request);
            this.authenticator.RegisterCredentials(request.Email, request.Password);
            this.userRepository.Add(user);
            this.RegisterActivity(user);
            return user;
        }

        private bool ValidateRequest(RegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.ShippingAddress) ||
                string.IsNullOrWhiteSpace(request.PaymentInformation))
            {
                return false;
            }

            return true;
        }

        private User CreateUser(RegistrationRequest request)
        {
            Guid newUserID = Guid.NewGuid();

            return request.Role switch             {
                UserRole.Customer => new Customer(newUserID, request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.SystemAdministrator => new SystemAdministrator(newUserID, request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.Supplier => new Supplier(newUserID, request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.SubscriptionManager => new SubscriptionManager(newUserID, request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                _ => null,
            };
        }

        private void RegisterActivity(User user)
        {
            ActivityLogEntry newEntry = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, "User Registration", DateTime.UtcNow, $"User {user.Name} registered with email {user.Email}.");
            this.activityLogRepository.Add(newEntry);
        }
    }
}
