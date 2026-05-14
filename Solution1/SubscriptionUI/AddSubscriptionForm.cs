// <copyright file="AddSubscriptionForm.cs" company="PlaceholderCompany">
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
    using SubscriptionEngine.Subscriptions;

    /// <summary>
    /// Represents add subscription form.
    /// </summary>
    public partial class AddSubscriptionForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddSubscriptionForm"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public AddSubscriptionForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            this.InitializeComponent();
            this.LoadFormData();
        }

        /// <summary>
        /// Executes the load form data operation.
        /// </summary>
        private void LoadFormData()
        {
            this.SelectionStrategyComboBox.DataSource = Enum.GetValues(typeof(CoffeeSelectionStrategy));
            this.DeliveryFrequencyComboBox.DataSource = Enum.GetValues(typeof(DeliveryFrequency));
        }

        /// <summary>
        /// Executes the submit add subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void SubmitAddSubscriptionButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = this.applicationContext.CurrentUser;
                if (user == null)
                {
                    throw new Exception("No user logged in. Please log in to add a subscription.");
                }

                if (!int.TryParse(this.BagSizeTextBox.Text, out int bagSize))
                {
                    throw new Exception("Bag size must be a valid integer.");
                }

                if (bagSize <= 0)
                {
                    throw new Exception("Bag size must be a positive integer.");
                }

                AddSubscription addSubscription = new AddSubscription
                {
                    SelectionStrategy = (CoffeeSelectionStrategy)this.SelectionStrategyComboBox.SelectedItem,
                    BagSize = bagSize,
                    DeliveryFrequency = (DeliveryFrequency)this.DeliveryFrequencyComboBox.SelectedItem,
                    StartDate = this.StartDatePicker.Value,
                };

                Subscription subscription = this.applicationContext.SubscriptionHandler.AddSubscription(user, addSubscription);
                MessageBox.Show($"Subscription added. Subscription ID: {subscription.ID}", "Added Subscription", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding subscription: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
