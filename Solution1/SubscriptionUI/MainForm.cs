// <copyright file="MainForm.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionUI
{
    /// <summary>
    /// Represents main form.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Stores the application context.
        /// </summary>
        private WinFormsApplicationContext applicationContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainForm"/> class.
        /// </summary>
        /// <param name="winFormsApplicationContext">The win forms application context.</param>
        public MainForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.applicationContext = winFormsApplicationContext;
            this.InitializeComponent();
        }

        /// <summary>
        /// Executes the registration button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void RegistrationButton_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this.applicationContext);
            registerForm.ShowDialog();
        }

        /// <summary>
        /// Executes the login button click operation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void LoginButton_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm(this.applicationContext);
            loginForm.ShowDialog();
        }
    }
}
