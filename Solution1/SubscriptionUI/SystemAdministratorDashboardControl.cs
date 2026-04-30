// <copyright file="SystemAdministratorDashboardControl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionUI
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;
    using SubscriptionEngine;

    /// <summary>
    /// Represents system administrator dashboard control.
    /// </summary>
    public partial class SystemAdministratorDashboardControl : UserControl
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemAdministratorDashboardControl"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public SystemAdministratorDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
            this.LoadActivityHistory();
        }

        /// <summary>
        /// Executes the load activity history operation.
        /// </summary>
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
