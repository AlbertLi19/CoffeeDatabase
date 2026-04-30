// <copyright file="ActivityLogHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Represents activity log handler.
    /// </summary>
    public class ActivityLogHandler
    {
        /// <summary>
        /// Stores the activity logs.
        /// </summary>
        private IActivityLogRepository activityLogs;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityLogHandler"/> class.
        /// </summary>
        /// <param name="activityLogRepository">The activity log repository.</param>
        public ActivityLogHandler(IActivityLogRepository activityLogRepository)
        {
            this.activityLogs = activityLogRepository;
        }

        /// <summary>
        /// Executes the get logs for user operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The result of the get logs for user operation.</returns>
        public List<ActivityLogEntry> GetLogsForUser(User user)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null");
            }

            if (user.Role != UserRole.Customer)
            {
                throw new Exception("user must be a customer");
            }

            return this.activityLogs.GetByUserID(user.ID);
        }

        /// <summary>
        /// Executes the get all operation.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The result of the get all operation.</returns>
        public List<ActivityLogEntry> GetAll(User user)
        {
            if (user.Role != UserRole.SystemAdministrator)
            {
                throw new Exception("User must be system administrator to view all roles.");
            }

            return this.activityLogs.GetAll();
        }
    }
}
