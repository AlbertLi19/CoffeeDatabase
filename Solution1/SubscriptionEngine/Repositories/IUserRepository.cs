// <copyright file="IUserRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for user repository.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Adds a user to the repository.
        /// </summary>
        /// <param name="user">The user to add.</param>
        void Add(User user);

        /// <summary>
        /// Gets a user by identifier.
        /// </summary>
        /// <param name="id">The user identifier.</param>
        /// <returns>The matching user.</returns>
        User GetUserByID(Guid id);

        /// <summary>
        /// Gets a user by email address.
        /// </summary>
        /// <param name="email">The email address.</param>
        /// <returns>The matching user.</returns>
        User GetByEmail(string email);

        /// <summary>
        /// Determines whether a user exists for the supplied email address.
        /// </summary>
        /// <param name="email">The email address.</param>
        /// <returns>True if a matching user exists; otherwise, false.</returns>
        bool UserExistsByEmail(string email);

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns>All users in the repository.</returns>
        List<User> GetAllUsers();
    }
}
