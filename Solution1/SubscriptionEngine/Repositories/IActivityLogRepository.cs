// <copyright file="IActivityLogRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines operations for activity log repository.
    /// </summary>
    public interface IActivityLogRepository
    {
        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="entry">The entry.</param>
        public void Add(ActivityLogEntry entry);

        /// <summary>
        /// Executes the get all operation.
        /// </summary>
        /// <returns>The result of the get all operation.</returns>
        public List<ActivityLogEntry> GetAll();

        /// <summary>
        /// Executes the get by user id operation.
        /// </summary>
        /// <param name="userID">The user id.</param>
        /// <returns>The result of the get by user id operation.</returns>
        public List<ActivityLogEntry> GetByUserID(Guid userID);
    }
}
