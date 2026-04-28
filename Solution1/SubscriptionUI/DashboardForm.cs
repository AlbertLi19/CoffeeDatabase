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
    public partial class DashboardForm : Form
    {
        private WinFormsApplicationContext applicationContext;

        public DashboardForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.applicationContext = winFormsApplicationContext;
            InitializeComponent();
            this.LoadDashboard();
        }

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
