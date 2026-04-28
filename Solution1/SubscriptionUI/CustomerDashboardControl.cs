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

    }
}
