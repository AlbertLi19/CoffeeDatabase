using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public class InMemoryActivityLogRepository : IActivityLogRepository
    {
        private List<ActivityLogEntry> activityLogs = new List<ActivityLogEntry>();

        public void Add(ActivityLogEntry entry)
        {
            activityLogs.Add(entry);
        }

        public List<ActivityLogEntry> GetAll()
        {
            return this.activityLogs.OrderByDescending(activityLogEntry => activityLogEntry.Time).ToList();
        }

        public List<ActivityLogEntry> GetByUserID(Guid userID)
        {
            return activityLogs.FindAll(entry => entry.UserID == userID);
        }
    }
}
