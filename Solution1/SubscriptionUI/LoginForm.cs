using SubscriptionEngine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SubscriptionUI
{
    /// <summary>
    /// Represents login form.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginForm"/> class.
        /// </summary>
        /// <param name="applicationContext">The application context.</param>
        public LoginForm(WinFormsApplicationContext applicationContext)
        {
            this.applicationContext = applicationContext;
            InitializeComponent();
        }

        /// <summary>
        /// Executes the login button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = this.applicationContext.AuthenticationHandler.Login(this.LoginEmailTextBox.Text, this.LoginPasswordTextBox.Text);
                this.applicationContext.CurrentUser = user;
                MessageBox.Show($"Logged in as {user.Name}", "Login successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                DashboardForm dashboard = new DashboardForm(this.applicationContext);

                dashboard.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
