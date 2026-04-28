namespace SubscriptionUI
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LoginEmailTextBox = new TextBox();
            LoginPasswordTextBox = new TextBox();
            LoginButton = new Button();
            LoginEmailLabel = new Label();
            LoginPasswordLabel = new Label();
            SuspendLayout();
            // 
            // LoginEmailTextBox
            // 
            LoginEmailTextBox.Location = new Point(278, 116);
            LoginEmailTextBox.Name = "LoginEmailTextBox";
            LoginEmailTextBox.Size = new Size(221, 23);
            LoginEmailTextBox.TabIndex = 0;
            // 
            // LoginPasswordTextBox
            // 
            LoginPasswordTextBox.Location = new Point(278, 156);
            LoginPasswordTextBox.Name = "LoginPasswordTextBox";
            LoginPasswordTextBox.Size = new Size(240, 23);
            LoginPasswordTextBox.TabIndex = 1;
            LoginPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(278, 208);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(288, 104);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // LoginEmailLabel
            // 
            LoginEmailLabel.AutoSize = true;
            LoginEmailLabel.Location = new Point(195, 119);
            LoginEmailLabel.Name = "LoginEmailLabel";
            LoginEmailLabel.Size = new Size(66, 15);
            LoginEmailLabel.TabIndex = 3;
            LoginEmailLabel.Text = "Enter Email";
            // 
            // LoginPasswordLabel
            // 
            LoginPasswordLabel.AutoSize = true;
            LoginPasswordLabel.Location = new Point(174, 159);
            LoginPasswordLabel.Name = "LoginPasswordLabel";
            LoginPasswordLabel.Size = new Size(87, 15);
            LoginPasswordLabel.TabIndex = 4;
            LoginPasswordLabel.Text = "Enter Password";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LoginPasswordLabel);
            Controls.Add(LoginEmailLabel);
            Controls.Add(LoginButton);
            Controls.Add(LoginPasswordTextBox);
            Controls.Add(LoginEmailTextBox);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox LoginEmailTextBox;
        private TextBox LoginPasswordTextBox;
        private Button LoginButton;
        private Label LoginEmailLabel;
        private Label LoginPasswordLabel;
    }
}