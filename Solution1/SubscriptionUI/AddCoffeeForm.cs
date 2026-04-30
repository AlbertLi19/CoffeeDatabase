// <copyright file="AddCoffeeForm.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionUI
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Windows.Forms;
    using SubscriptionEngine;
    using SubscriptionEngine.Products;

    /// <summary>
    /// Represents add coffee form.
    /// </summary>
    public partial class AddCoffeeForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCoffeeForm"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        public AddCoffeeForm(WinFormsApplicationContext context)
        {
            this.applicationContext = context;
            this.InitializeComponent();
            this.LoadRoastTypes();
        }

        /// <summary>
        /// Executes the add coffee submit button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void AddCoffeeSubmitButton_Click(object sender, EventArgs e)
        {
            try
            {
                User currentUser = this.applicationContext.CurrentUser;
                if (currentUser == null)
                {
                    throw new Exception("No user logged in.");
                }

                AddCoffee coffeeRequest = this.BuildCoffeeRequest();
                CoffeeProduct coffeeProduct = this.applicationContext.ProductHandler.AddCoffee(currentUser, coffeeRequest);
                MessageBox.Show($"Coffee '{coffeeProduct.Name}' added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Add Coffee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Executes the build coffee request operation.
        /// </summary>
        /// <returns>The result of the build coffee request operation.</returns>
        private AddCoffee BuildCoffeeRequest()
        {
            List<string> flavorNotes = this.FlavorNotesTextBox.Lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            List<int> bagSizes = this.BagSizeTextBox.Lines.Where(line => int.TryParse(line, out _)).Select(int.Parse).ToList();
            RoastType roastType = this.RoastTypeComboBox.SelectedItem != null ? (RoastType)this.RoastTypeComboBox.SelectedItem : throw new Exception("Please select a roast type.");
            AddCoffee coffeeRequest = new AddCoffee
            {
                SupplierGuid = this.applicationContext.CurrentUser.ID,
                Name = this.CoffeeNameTextBox.Text,
                Origin = this.CoffeeOriginTextBox.Text,
                Roast = roastType,
                FlavorNotes = flavorNotes,
                BagSize = bagSizes,
                PricePerSize = double.TryParse(this.PricePerSizeTextBox.Text, out double price) ? price : throw new Exception("Invalid price per size."),
            };
            return coffeeRequest;
        }

        /// <summary>
        /// Executes the load roast types operation.
        /// </summary>
        private void LoadRoastTypes()
        {
            this.RoastTypeComboBox.DataSource = Enum.GetValues(typeof(SubscriptionEngine.Products.RoastType));
        }
    }
}
