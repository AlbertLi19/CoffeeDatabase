// <copyright file="SupplierDashboardControl.cs" company="PlaceholderCompany">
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
    /// Represents supplier dashboard control.
    /// </summary>
    public partial class SupplierDashboardControl : UserControl
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupplierDashboardControl"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public SupplierDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
        }

        /// <summary>
        /// Executes the add coffee button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddCoffeeButton_Click(object sender, EventArgs e)
        {
            AddCoffeeForm addCoffeeForm = new AddCoffeeForm(this.applicationContext);
            addCoffeeForm.ShowDialog();
        }
    }
}
