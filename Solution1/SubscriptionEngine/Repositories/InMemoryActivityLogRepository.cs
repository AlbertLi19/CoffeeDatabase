// <copyright file="InMemoryActivityLogRepository.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents in memory activity log repository.
    /// </summary>
    public class InMemoryActivityLogRepository : IActivityLogRepository
    {
        /// <summary>
        /// Stores the activity logs.
        /// </summary>
        private List<ActivityLogEntry> activityLogs = new List<ActivityLogEntry>();

        /// <summary>
        /// Executes the add operation.
        /// </summary>
        /// <param name="entry">The entry.</param>
        public void Add(ActivityLogEntry entry)
        {
            this.activityLogs.Add(entry);
        }

        /// <summary>
        /// Executes the get all operation.
        /// </summary>
        /// <returns>The result of the get all operation.</returns>
        public List<ActivityLogEntry> GetAll()
        {
            return this.activityLogs.OrderByDescending(activityLogEntry => activityLogEntry.Time).ToList();
        }

        /// <summary>
        /// Executes the get by user id operation.
        /// </summary>
        /// <param name="userID">The user id.</param>
        /// <returns>The result of the get by user id operation.</returns>
        public List<ActivityLogEntry> GetByUserID(Guid userID)
        {
            return this.activityLogs.FindAll(entry => entry.UserID == userID);
        }
    }
}
