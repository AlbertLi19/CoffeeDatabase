// <copyright file="SubscriptionManagerDashboardControl.cs" company="PlaceholderCompany">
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
    /// Represents subscription manager dashboard control.
    /// </summary>
    public partial class SubscriptionManagerDashboardControl : UserControl
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriptionManagerDashboardControl"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public SubscriptionManagerDashboardControl(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
        }

        /// <summary>
        /// Executes the add pricing rule button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddPricingRuleButton_Click(object sender, EventArgs e)
        {
            AddPricingRuleForm addPricingRuleForm = new AddPricingRuleForm(this.applicationContext);
            addPricingRuleForm.ShowDialog();
        }
    }
}
