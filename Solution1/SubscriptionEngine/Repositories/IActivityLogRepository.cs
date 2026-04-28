using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface IActivityLogRepository
    {
        public void Add(ActivityLogEntry entry);

        public List<ActivityLogEntry> GetAll();

        public List<ActivityLogEntry> GetByUserID(Guid userID);
    }
}
