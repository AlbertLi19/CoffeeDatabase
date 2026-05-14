// <copyright file="ThirdPartyAuthenticator.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Authentication
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Third party authenticator.
    /// </summary>
    public class ThirdPartyAuthenticator
    {
        /// <summary>
        /// Dictionary of passwords by email.
        /// </summary>
        private Dictionary<string, string> passwordsByEmail = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Registers a new set of credentials using the specified email address and password.
        /// </summary>
        /// <param name="email">The email address to associate with the credentials. Cannot be null, empty, or whitespace. Must not already
        /// be registered.</param>
        /// <param name="password">The password to associate with the email address. Cannot be null, empty, or whitespace.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="email"/> or <paramref name="password"/> is null, empty, or consists only of
        /// white-space characters, or if <paramref name="email"/> is already registered.</exception>
        public void RegisterCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Email and password cannot be empty.");
            }

            if (this.passwordsByEmail.ContainsKey(email))
            {
                throw new ArgumentException("Email is already registered. Please use a different email.");
            }

            this.passwordsByEmail.Add(email, password);
        }

        /// <summary>
        /// Validates the specified email and password against stored credentials.
        /// </summary>
        /// <param name="email">The email address to validate. Cannot be null, empty, or consist only of white-space characters.</param>
        /// <param name="password">The password to validate. Cannot be null, empty, or consist only of white-space characters.</param>
        /// <returns>true if the credentials match a stored email and password; otherwise, false.</returns>
        public bool ValidateCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (this.passwordsByEmail.TryGetValue(email, out string storedPassword))
            {
                return storedPassword == password;
            }

            return false;
        }
    }
}
