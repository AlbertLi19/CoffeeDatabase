// <copyright file="ModifySubscriptionForm.cs" company="PlaceholderCompany">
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
    /// Represents modify subscription form.
    /// </summary>
    public partial class ModifySubscriptionForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Stores the subscriptions.
        /// </summary>
        private List<Subscription> subscriptions = new List<Subscription>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModifySubscriptionForm"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public ModifySubscriptionForm(WinFormsApplicationContext applicationContext)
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
            User user = this.applicationContext.CurrentUser;
            if (user == null)
            {
                MessageBox.Show("No user logged in. Please log in to modify a subscription.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.subscriptions = this.applicationContext.SubscriptionHandler.GetSubscriptionsForUser(user);
            this.SubscriptionComboBox.DataSource = this.subscriptions;
            this.SubscriptionComboBox.DisplayMember = "GetDetails";
            this.SubscriptionComboBox.ValueMember = "GetDetails";

            this.SelectionStrategyComboBox.DataSource = Enum.GetValues(typeof(CoffeeSelectionStrategy));

            this.DeliveryFrequencyComboBox.DataSource = Enum.GetValues(typeof(DeliveryFrequency));
        }

        /// <summary>
        /// Executes the modify subscription button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ModifySubscriptionButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = this.applicationContext.CurrentUser;
                if (user == null)
                {
                    throw new Exception("No user logged in. Please log in to modify a subscription.");
                }

                Subscription selectedSubscription = (Subscription)this.SubscriptionComboBox.SelectedItem;

                if (selectedSubscription == null)
                {
                    throw new Exception("No subscription selected. Please select a subscription to modify.");
                }

                if (!int.TryParse(this.BagSizeTextBox.Text, out int bagSize))
                {
                    throw new Exception("Invalid bag size. Please enter a valid number.");
                }

                ModifySubscription request = new ModifySubscription()
                {
                    SubscriptionID = selectedSubscription.ID,
                    CoffeeSelectionStrategy = (CoffeeSelectionStrategy)this.SelectionStrategyComboBox.SelectedItem,
                    BagSize = bagSize,
                    DeliveryFrequency = (DeliveryFrequency)this.DeliveryFrequencyComboBox.SelectedItem,
                    IsActive = this.SubscriptionActiveCheckBox.Checked,
                };

                this.applicationContext.SubscriptionHandler.ModifySubscription(user, request);

                MessageBox.Show("Subscription modified", "Subscription modified", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.LoadFormData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Executes the subscription combo box selected index changed operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void SubscriptionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.LoadSubscription();
        }

        /// <summary>
        /// Executes the load subscription operation.
        /// </summary>
        private void LoadSubscription()
        {
            Subscription selectedSubscription = (Subscription)this.SubscriptionComboBox.SelectedItem;
            if (selectedSubscription != null)
            {
                this.SelectionStrategyComboBox.SelectedItem = selectedSubscription.SelectionStrategy;
                this.BagSizeTextBox.Text = selectedSubscription.BagSize.ToString();
                this.DeliveryFrequencyComboBox.SelectedItem = selectedSubscription.DeliveryFrequency;
                if (selectedSubscription.IsActive)
                {
                    this.SubscriptionActiveCheckBox.Checked = true;
                }
                else
                {
                    this.SubscriptionActiveCheckBox.Checked = false;
                }
            }
        }
    }
}
