using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    public partial class SupplierDashboardControl : UserControl
    {
        private WinFormsApplicationContext applicationContext;

        public SupplierDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
        }

        private void AddCoffeeButton_Click(object sender, EventArgs e)
        {
            AddCoffeeForm addCoffeeForm = new AddCoffeeForm(this.applicationContext);
            addCoffeeForm.ShowDialog();
        }
    }
}
