using SubscriptionEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    public partial class SystemAdministratorDashboardControl : UserControl
    {
        private WinFormsApplicationContext applicationContext;

        public SystemAdministratorDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
            LoadActivityHistory();
        }

        private void LoadActivityHistory()
        {
            User user = this.applicationContext.CurrentUser;
            List<ActivityLogEntry> logs = this.applicationContext.ActivityLogHandler.GetAll(user);

            var rows = logs.Select(log => new
            {
                DateAndTime = log.Time,
                User = log.UserEmail,
                Action = log.Activity,
                Description = log.Description,
            }).ToList();
            
            this.AdminLogsDataGridView.DataSource = rows;
        }
    }
}
