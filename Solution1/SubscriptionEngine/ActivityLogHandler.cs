using SubscriptionEngine.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class ActivityLogHandler
    {
        private IActivityLogRepository activityLogs;

        public ActivityLogHandler(IActivityLogRepository activityLogRepository)
        {
            this.activityLogs = activityLogRepository;
        }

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

            return activityLogs.GetByUserID(user.ID);
        }

        public List<ActivityLogEntry> GetAll(User user)
        {
            if (user.Role != UserRole.SystemAdministrator)
            {
                throw new Exception("User must be system administrator to view all roles.");
            }

            return activityLogs.GetAll();
        }
    }
}
