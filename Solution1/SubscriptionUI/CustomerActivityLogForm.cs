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
    public partial class CustomerActivityLogForm : Form
    {
        private WinFormsApplicationContext applicationContext;

        public CustomerActivityLogForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
            LoadActivity();
        }

        private void LoadActivity()
        {
            if (applicationContext == null)
            {
                throw new Exception("Application context cannot be null.");
            }

            User user = applicationContext.CurrentUser;
            if (user == null)
            {
                throw new Exception("No user logged in. Please log in to view activity log.");
            }

            if (user.Role != UserRole.Customer)
            {
                throw new Exception("Only customers can view their activity log.");
            }

            List<ActivityLogEntry> logs = this.applicationContext.ActivityLogHandler.GetLogsForUser(user);
            var rows = logs.Select(log => new
            {
                DateAndTime = log.Time,
                log.Activity,
                log.Description
            }).ToList();

            this.UserActivityDataGridView.DataSource = rows;
        }

        private void UserActivityDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
