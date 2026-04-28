using SubscriptionEngine;
using SubscriptionEngine.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace SubscriptionUI
{
    public partial class AddCoffeeForm : Form
    {
        private WinFormsApplicationContext applicationContext;

        public AddCoffeeForm(WinFormsApplicationContext context)
        {
            this.applicationContext = context;
            InitializeComponent();
            this.LoadRoastTypes();
        }

        private void AddCoffeeSubmitButton_Click(object sender, EventArgs e)
        {
            try
            {
                User currentUser = this.applicationContext.CurrentUser;
                if (currentUser == null)
                {
                    throw new Exception("No user logged in.");
                }

                AddCoffee coffeeRequest = BuildCoffeeRequest();
                CoffeeProduct coffeeProduct = this.applicationContext.ProductHandler.AddCoffee(currentUser, coffeeRequest);
                MessageBox.Show($"Coffee '{coffeeProduct.Name}' added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Add Coffee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                PricePerSize = double.TryParse(this.PricePerSizeTextBox.Text, out double price) ? price : throw new Exception("Invalid price per size.")
            };
            return coffeeRequest;
        }

        private void LoadRoastTypes()
        {
            this.RoastTypeComboBox.DataSource = Enum.GetValues(typeof(SubscriptionEngine.Products.RoastType));
        }
    }
}
