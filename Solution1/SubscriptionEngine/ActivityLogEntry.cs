// <copyright file="ActivityLogEntry.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents activity log entry.
    /// </summary>
    public class ActivityLogEntry
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityLogEntry"/> class.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <param name="userID">The user id.</param>
        /// <param name="userEmail">The user email.</param>
        /// <param name="activity">The activity.</param>
        /// <param name="dateTime">The date time.</param>
        /// <param name="description">The description.</param>
        public ActivityLogEntry(Guid id, Guid userID, string userEmail, string activity, DateTime dateTime, string description)
        {
            this.ID = id;
            this.UserID = userID;
            this.UserEmail = userEmail;
            this.Activity = activity;
            this.Time = dateTime;
            this.Description = description;
        }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public Guid ID { get; set; }

        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public Guid UserID { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the activity.
        /// </summary>
        public string Activity { get; set; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }
    }
}
