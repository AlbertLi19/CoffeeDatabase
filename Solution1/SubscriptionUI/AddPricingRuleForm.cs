// <copyright file="AddPricingRuleForm.cs" company="PlaceholderCompany">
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
    using SubscriptionEngine.Discounts;

    /// <summary>
    /// Represents add pricing rule form.
    /// </summary>
    public partial class AddPricingRuleForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPricingRuleForm"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public AddPricingRuleForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
            this.LoadPricingRules();
            this.StartDateTimePicker.Value = DateTime.Today;
            this.EndDateTimePicker.Value = new DateTime(2100, 1, 1);
        }

        /// <summary>
        /// Executes the add pricing rule button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddPricingRuleButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = this.applicationContext.CurrentUser;
                if (user == null)
                {
                    throw new Exception("user must be logged in");
                }

                AddPricingRule pricingRuleRequest = new AddPricingRule
                {
                    Name = this.PricingRuleNameTextBox.Text,
                    DiscountPercentage = decimal.ToDouble(this.DiscountNumericUpDown.Value),
                    StartDate = this.StartDateTimePicker.Value.Date,
                    EndDate = this.EndDateTimePicker.Value.Date,
                };

                IPricingRule pricingRule = this.applicationContext.PricingRuleHandler.AddPricingRule(user, pricingRuleRequest);
                MessageBox.Show($"Added pricing rule: {pricingRule.Name}", "Pricing rule added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.ClearForm();
                this.LoadPricingRules();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Failed adding pricing rule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Executes the load pricing rules operation.
        /// </summary>
        private void LoadPricingRules()
        {
            var rows = this.applicationContext.PricingRuleHandler.GetPricingRules().Select(rule => new
            {
                Name = rule.Name,
                RuleType = rule.GetType().Name,
                DiscountPercentage = rule.DiscountPercent.ToString(),
            }).ToList();
            this.PricingRuleDataGridView.DataSource = rows;
        }

        /// <summary>
        /// Executes the clear form operation.
        /// </summary>
        private void ClearForm()
        {
            this.PricingRuleNameTextBox.Clear();
            this.DiscountNumericUpDown.Value = 1;
            this.StartDateTimePicker.Value = DateTime.Today;
            this.EndDateTimePicker.Value = new DateTime(2100, 1, 1);
        }
    }
}
