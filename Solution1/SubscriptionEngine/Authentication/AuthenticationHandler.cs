// <copyright file="AuthenticationHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Authentication
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Authentication handler.
    /// </summary>
    public class AuthenticationHandler
    {
        /// <summary>
        /// Third party authenticator.
        /// </summary>
        private ThirdPartyAuthenticator authenticator;

        /// <summary>
        /// User repository.
        /// </summary>
        private IUserRepository userRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationHandler"/> class with the specified authenticator and user.
        /// repository.
        /// </summary>
        /// <param name="authenticator">The authenticator used to perform third-party authentication operations. Cannot be null.</param>
        /// <param name="userRepository">The user repository used to access and manage user data. Cannot be null.</param>
        public AuthenticationHandler(ThirdPartyAuthenticator authenticator, IUserRepository userRepository)
        {
            this.authenticator = authenticator;
            this.userRepository = userRepository;
        }

        /// <summary>
        /// Authenticates a user with the specified email address and password.
        /// </summary>
        /// <param name="email">The email address of the user to authenticate. Cannot be null or empty.</param>
        /// <param name="password">The password associated with the specified email address. Cannot be null or empty.</param>
        /// <returns>A User object representing the authenticated user.</returns>
        /// <exception cref="Exception">Thrown if the email or password is invalid.</exception>
        public User Login(string email, string password)
        {
            bool validCredentials = this.authenticator.ValidateCredentials(email, password);

            if (!validCredentials)
            {
                throw new Exception("Invalid email or password.");
            }

            return this.userRepository.GetByEmail(email);
        }
    }
}
