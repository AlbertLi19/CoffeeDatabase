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
            InitializeComponent();
        }

        /// <summary>
        /// Executes the add subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddSubscriptionButton_Click(object sender, EventArgs e)
        {
            AddSubscriptionForm subscriptionForm = new AddSubscriptionForm(applicationContext);
            subscriptionForm.ShowDialog();
        }

        /// <summary>
        /// Executes the modify subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ModifySubscriptionButton_Click(object sender, EventArgs e)
        {
            ModifySubscriptionForm subscriptionForm = new ModifySubscriptionForm(applicationContext);
            subscriptionForm.ShowDialog();
        }

        /// <summary>
        /// Executes the show logs button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ShowLogsButton_Click(object sender, EventArgs e)
        {
            CustomerActivityLogForm customerActivityLogForm = new CustomerActivityLogForm(applicationContext);
            customerActivityLogForm.ShowDialog();
        }
    }
}
