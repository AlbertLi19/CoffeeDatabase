// <copyright file="DashboardForm.cs" company="PlaceholderCompany">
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
    /// Represents dashboard form.
    /// </summary>
    public partial class DashboardForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardForm"/> class.
        /// </summary>
        /// <param name="winFormsApplicationContext">The win forms application context.</param>
        public DashboardForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.applicationContext = winFormsApplicationContext;
            this.InitializeComponent();
            this.LoadDashboard();
        }

        /// <summary>
        /// Executes the load dashboard operation.
        /// </summary>
        private void LoadDashboard()
        {
            if (this.applicationContext.CurrentUser == null)
            {
                throw new Exception("No user is logged in.");
            }

            UserControl dashboardControl = this.applicationContext.CurrentUser.Role switch
            {
                UserRole.Customer => new CustomerDashboardControl(this.applicationContext),
                UserRole.SystemAdministrator => new SystemAdministratorDashboardControl(this.applicationContext),
                UserRole.Supplier => new SupplierDashboardControl(this.applicationContext),
                UserRole.SubscriptionManager => new SubscriptionManagerDashboardControl(this.applicationContext),
                _ => throw new Exception("Unknown user role.")
            };

            this.DashboardPanel.Controls.Clear();
            dashboardControl.Dock = DockStyle.Fill;
            this.DashboardPanel.Controls.Add(dashboardControl);
        }
    }
}
