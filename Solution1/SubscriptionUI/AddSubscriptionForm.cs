using SubscriptionEngine;
using SubscriptionEngine.Subscriptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    public partial class AddSubscriptionForm : Form
    {
        private WinFormsApplicationContext applicationContext;

        public AddSubscriptionForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
            this.LoadFormData();
        }

        private void LoadFormData()
        {
            this.SelectionStrategyComboBox.DataSource = Enum.GetValues(typeof(CoffeeSelectionStrategy));
            this.DeliveryFrequencyComboBox.DataSource = Enum.GetValues(typeof(DeliveryFrequency));
        }

        private void SubmitAddSubscriptionButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = applicationContext.CurrentUser;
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
                    StartDate = this.StartDatePicker.Value
                };

                Subscription subscription = applicationContext.SubscriptionHandler.AddSubscription(user, addSubscription);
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
