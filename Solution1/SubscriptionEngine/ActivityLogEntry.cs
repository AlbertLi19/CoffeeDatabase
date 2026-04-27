using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class ActivityLogEntry
    {
        public ActivityLogEntry(Guid id, Guid UserID, string userEmail, string activity, DateTime dateTime, string description)
        {
            this.ID = id;
            this.UserID = UserID;
            this.UserEmail = userEmail;
            this.Activity = activity;
            this.DateTime = dateTime;
            this.Description = description;
        }

        public Guid ID { get; }

        public Guid UserID { get; }

        public string UserEmail { get; }

        public string Activity { get; }

        public DateTime DateTime { get; }

        public string Description { get; }
    }
}
