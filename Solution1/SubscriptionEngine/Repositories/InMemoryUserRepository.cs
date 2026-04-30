// <copyright file="InMemoryUserRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents in memory user repository.
    /// </summary>
    public class InMemoryUserRepository : IUserRepository
    {
        /// <summary>
        /// Stores the users.
        /// </summary>
        private List<User> users = new List<User>();

        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="user">The user.</param>
        public void Add(User user)
        {
            this.users.Add(user);
        }

        /// <summary>
        /// Executes the get user by id operation.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>The result of the get user by id operation.</returns>
        public User GetUserByID(Guid id)
        {
            try
            {
                return this.users.SingleOrDefault(u => u.ID == id) ?? throw new KeyNotFoundException($"User with ID {id} not found.");
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Executes the get by email operation.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>The result of the get by email operation.</returns>
        public User GetByEmail(string email)
        {
            try
            {
                return this.users.SingleOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)) ?? throw new KeyNotFoundException($"User with email {email} not found.");
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Executes the user exists by email operation.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>The result of the user exists by email operation.</returns>
        public bool UserExistsByEmail(string email)
        {
            return this.users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Executes the get all users operation.
        /// </summary>
        /// <returns>The result of the get all users operation.</returns>
        public List<User> GetAllUsers()
        {
            return this.users;
        }
    }
}
