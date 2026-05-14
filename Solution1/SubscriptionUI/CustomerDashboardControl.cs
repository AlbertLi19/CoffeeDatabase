// <copyright file="CustomerDashboardControl.cs" company="PlaceholderCompany">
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

    /// <summary>
    /// Represents customer dashboard control.
    /// </summary>
    public partial class CustomerDashboardControl : UserControl
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDashboardControl"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public CustomerDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
        }

        /// <summary>
        /// Executes the add subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddSubscriptionButton_Click(object sender, EventArgs e)
        {
            AddSubscriptionForm subscriptionForm = new AddSubscriptionForm(this.applicationContext);
            subscriptionForm.ShowDialog();
        }

        /// <summary>
        /// Executes the modify subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ModifySubscriptionButton_Click(object sender, EventArgs e)
        {
            ModifySubscriptionForm subscriptionForm = new ModifySubscriptionForm(this.applicationContext);
            subscriptionForm.ShowDialog();
        }

        /// <summary>
        /// Executes the show logs button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ShowLogsButton_Click(object sender, EventArgs e)
        {
            CustomerActivityLogForm customerActivityLogForm = new CustomerActivityLogForm(this.applicationContext);
            customerActivityLogForm.ShowDialog();
        }
    }
}
