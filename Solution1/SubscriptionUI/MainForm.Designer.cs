namespace SubscriptionUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            RegistrationButton = new Button();
            LoginButton = new Button();
            SuspendLayout();
            // 
            // RegistrationButton
            // 
            RegistrationButton.Location = new Point(51, 85);
            RegistrationButton.Name = "RegistrationButton";
            RegistrationButton.Size = new Size(287, 162);
            RegistrationButton.TabIndex = 0;
            RegistrationButton.Text = "Create Account";
            RegistrationButton.UseVisualStyleBackColor = true;
            RegistrationButton.Click += RegistrationButton_Click;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(400, 85);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(315, 162);
            LoginButton.TabIndex = 1;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LoginButton);
            Controls.Add(RegistrationButton);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button RegistrationButton;
        private Button LoginButton;
    }
}
