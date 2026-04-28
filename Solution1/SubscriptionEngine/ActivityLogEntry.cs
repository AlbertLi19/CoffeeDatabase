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
            this.Time = dateTime;
            this.Description = description;
        }

        public Guid ID { get; set; }

        public Guid UserID { get; set; }

        public string UserEmail { get; set; }

        public string Activity { get; set; }
        public DateTime Time { get; set; }

        public string Description { get; set; }
    }
}
