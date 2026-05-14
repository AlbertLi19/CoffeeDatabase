// <copyright file="RegisterForm.cs" company="PlaceholderCompany">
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
    using SubscriptionEngine.AccountManagement;

    /// <summary>
    /// Represents register form.
    /// </summary>
    public partial class RegisterForm : Form
    {
        /// <summary>
        /// Stores the win forms application context.
        /// </summary>
        private WinFormsApplicationContext winFormsApplicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterForm"/> class.
        /// </summary>
        /// <param name="winFormsApplicationContext">The win forms application context.</param>
        public RegisterForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.winFormsApplicationContext = winFormsApplicationContext;
            this.InitializeComponent();
            this.LoadRoles();
        }

        /// <summary>
        /// Executes the load roles operation.
        /// </summary>
        public void LoadRoles()
        {
            this.UserRoleComboBox.DataSource = Enum.GetValues(typeof(SubscriptionEngine.UserRole));
        }

        /// <summary>
        /// Executes the register button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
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

        /// <summary>
        /// Executes the build registration request operation.
        /// </summary>
        /// <returns>The result of the build registration request operation.</returns>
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
