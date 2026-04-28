using SubscriptionEngine;
using SubscriptionEngine.AccountManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    public partial class RegisterForm : Form
    {
        private WinFormsApplicationContext winFormsApplicationContext;

        public RegisterForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.winFormsApplicationContext = winFormsApplicationContext;
            InitializeComponent();
            this.LoadRoles();
        }

        public void LoadRoles()
        {
            this.UserRoleComboBox.DataSource = Enum.GetValues(typeof(SubscriptionEngine.UserRole));
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            try
            {
                RegistrationRequest request = this.BuildRegistrationRequest();

                User registeredUser = this.winFormsApplicationContext.AccountHandler.Register(request);
                MessageBox.Show($"Registered user: {registeredUser.Name}", "Registration successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}", "Registration failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RegistrationRequest BuildRegistrationRequest()
        {
            return new RegistrationRequest
            {
                Name = this.NameTextBox.Text,
                DateOfBirth = this.DateTimePicker.Value,
                Email = this.EmailTextBox.Text,
                ShippingAddress = this.AddressTextBox.Text,
                Password = this.PasswordTextBox.Text,
                PaymentInformation = this.CardTextBox.Text,
                Role = (SubscriptionEngine.UserRole)this.UserRoleComboBox.SelectedItem,
            };
        }
    }
}
