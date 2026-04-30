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

    /// <summary>
    /// Provides account-related operations such as user registration and activity logging.
    /// </summary>
    /// <remarks>AccountHandler coordinates user registration by validating input, creating user records,
    /// registering authentication credentials, and logging registration activities. Instances require repositories for
    /// user and activity log management, as well as a third-party authenticator. This class is not
    /// thread-safe.</remarks>
    public class AccountHandler
    {
        /// <summary>
        /// User repository.
        /// </summary>
        private IUserRepository userRepository;

        /// <summary>
        /// Activity Log repository.
        /// </summary>
        private IActivityLogRepository activityLogRepository;

        /// <summary>
        /// Third party authenticator.
        /// </summary>
        private ThirdPartyAuthenticator authenticator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountHandler"/> class with the specified user repository, activity log.
        /// repository, and third-party authenticator.
        /// </summary>
        /// <param name="userRepository">The repository used to manage user data. Cannot be null.</param>
        /// <param name="activityLogRepository">The repository used to record and retrieve user activity logs. Cannot be null.</param>
        /// <param name="authenticator">The authenticator used for third-party authentication operations. Cannot be null.</param>
        public AccountHandler(IUserRepository userRepository, IActivityLogRepository activityLogRepository, ThirdPartyAuthenticator authenticator)
        {
            this.userRepository = userRepository;
            this.activityLogRepository = activityLogRepository;
            this.authenticator = authenticator;
        }

        /// <summary>
        /// Registers a new user with the specified registration details.
        /// </summary>
        /// <param name="request">The registration information for the new user. Cannot be null. All required fields must be provided.</param>
        /// <returns>The newly created user if registration is successful; otherwise, null if the request is null.</returns>
        /// <exception cref="Exception">Thrown if the registration request is invalid or if the email is already registered.</exception>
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

        /// <summary>
        /// Validates the specified registration request to ensure all required fields are provided.
        /// </summary>
        /// <param name="request">The registration request to validate. Cannot be null. All required fields must be non-empty and
        /// non-whitespace.</param>
        /// <returns>true if all required fields in the registration request are present and non-empty; otherwise, false.</returns>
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

        /// <summary>
        /// Creates a new user instance based on the specified registration request and user role.
        /// </summary>
        /// <remarks>The returned user type depends on the role specified in the registration request.
        /// Supported roles include Customer, SystemAdministrator, Supplier, and SubscriptionManager.</remarks>
        /// <param name="request">The registration request containing user details and the role to assign. Cannot be null.</param>
        /// <returns>A new instance of a user corresponding to the specified role, or null if the role is not recognized.</returns>
        private User CreateUser(RegistrationRequest request)
        {

            return request.Role switch             {
                UserRole.Customer => new Customer(request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.SystemAdministrator => new SystemAdministrator(request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.Supplier => new Supplier(request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                UserRole.SubscriptionManager => new SubscriptionManager(request.Name, request.DateOfBirth, request.Email, request.ShippingAddress, request.PaymentInformation),
                _ => null,
            };
        }

        /// <summary>
        /// Records a new user registration activity in the activity log for the specified user.
        /// </summary>
        /// <param name="user">The user whose registration activity is being recorded. Cannot be null.</param>
        private void RegisterActivity(User user)
        {
            ActivityLogEntry newEntry = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, "User Registration", DateTime.Now, $"User {user.Name} registered with email {user.Email}.");
            this.activityLogRepository.Add(newEntry);
        }
    }
}
