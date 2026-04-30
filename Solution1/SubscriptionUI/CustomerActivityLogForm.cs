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
    /// <summary>
    /// Represents customer activity log form.
    /// </summary>
    public partial class CustomerActivityLogForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerActivityLogForm"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public CustomerActivityLogForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
            LoadActivity();
        }

        /// <summary>
        /// Executes the load activity operation.
        /// </summary>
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

        /// <summary>
        /// Executes the user activity data grid view cell content click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void UserActivityDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
