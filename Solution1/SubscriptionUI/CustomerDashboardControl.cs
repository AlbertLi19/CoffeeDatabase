using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    public partial class CustomerDashboardControl : UserControl
    {
        private WinFormsApplicationContext applicationContext;

        public CustomerDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
        }

        private void AddSubscriptionButton_Click(object sender, EventArgs e)
        {
            AddSubscriptionForm subscriptionForm = new AddSubscriptionForm(applicationContext);
            subscriptionForm.ShowDialog();
        }

        private void ModifySubscriptionButton_Click(object sender, EventArgs e)
        {
            ModifySubscriptionForm subscriptionForm = new ModifySubscriptionForm(applicationContext);
            subscriptionForm.ShowDialog();
        }

        private void ShowLogsButton_Click(object sender, EventArgs e)
        {
            CustomerActivityLogForm customerActivityLogForm = new CustomerActivityLogForm(applicationContext);
            customerActivityLogForm.ShowDialog();
        }
    }
}
