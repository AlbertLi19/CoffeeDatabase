namespace SubscriptionUI
{
    partial class RegisterForm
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
            NameTextBox = new TextBox();
            DateTimePicker = new DateTimePicker();
            EmailTextBox = new TextBox();
            AddressTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            CardTextBox = new TextBox();
            UserRoleComboBox = new ComboBox();
            RegisterButton = new Button();
            NameLabel = new Label();
            DateOfBirthLabel = new Label();
            EmailLabel = new Label();
            AddressLabel = new Label();
            PasswordLabel = new Label();
            CardLabel = new Label();
            UserRoleLabel = new Label();
            SuspendLayout();
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(122, 25);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(110, 23);
            NameTextBox.TabIndex = 0;
            // 
            // DateTimePicker
            // 
            DateTimePicker.Location = new Point(122, 63);
            DateTimePicker.Name = "DateTimePicker";
            DateTimePicker.Size = new Size(200, 23);
            DateTimePicker.TabIndex = 1;
            // 
            // EmailTextBox
            // 
            EmailTextBox.Location = new Point(122, 107);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(118, 23);
            EmailTextBox.TabIndex = 2;
            // 
            // AddressTextBox
            // 
            AddressTextBox.Location = new Point(122, 147);
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(126, 23);
            AddressTextBox.TabIndex = 3;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(122, 185);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(265, 23);
            PasswordTextBox.TabIndex = 4;
            // 
            // CardTextBox
            // 
            CardTextBox.Location = new Point(122, 224);
            CardTextBox.Name = "CardTextBox";
            CardTextBox.Size = new Size(280, 23);
            CardTextBox.TabIndex = 5;
            // 
            // UserRoleComboBox
            // 
            UserRoleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            UserRoleComboBox.FormattingEnabled = true;
            UserRoleComboBox.Location = new Point(122, 262);
            UserRoleComboBox.Name = "UserRoleComboBox";
            UserRoleComboBox.Size = new Size(265, 23);
            UserRoleComboBox.TabIndex = 6;
            // 
            // RegisterButton
            // 
            RegisterButton.Location = new Point(122, 303);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(255, 68);
            RegisterButton.TabIndex = 7;
            RegisterButton.Text = "Register";
            RegisterButton.UseVisualStyleBackColor = true;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(47, 28);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(69, 15);
            NameLabel.TabIndex = 8;
            NameLabel.Text = "Enter Name";
            // 
            // DateOfBirthLabel
            // 
            DateOfBirthLabel.AutoSize = true;
            DateOfBirthLabel.Location = new Point(55, 69);
            DateOfBirthLabel.Name = "DateOfBirthLabel";
            DateOfBirthLabel.Size = new Size(61, 15);
            DateOfBirthLabel.TabIndex = 9;
            DateOfBirthLabel.Text = "Enter DOB";
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Location = new Point(47, 110);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(66, 15);
            EmailLabel.TabIndex = 10;
            EmailLabel.Text = "Enter Email";
            // 
            // AddressLabel
            // 
            AddressLabel.AutoSize = true;
            AddressLabel.Location = new Point(37, 155);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(79, 15);
            AddressLabel.TabIndex = 11;
            AddressLabel.Text = "Enter Address";
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Location = new Point(26, 188);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(87, 15);
            PasswordLabel.TabIndex = 12;
            PasswordLabel.Text = "Enter Password";
            // 
            // CardLabel
            // 
            CardLabel.AutoSize = true;
            CardLabel.Location = new Point(7, 227);
            CardLabel.Name = "CardLabel";
            CardLabel.Size = new Size(109, 15);
            CardLabel.TabIndex = 13;
            CardLabel.Text = "Enter Card Number";
            // 
            // UserRoleLabel
            // 
            UserRoleLabel.AutoSize = true;
            UserRoleLabel.Location = new Point(32, 265);
            UserRoleLabel.Name = "UserRoleLabel";
            UserRoleLabel.Size = new Size(84, 15);
            UserRoleLabel.TabIndex = 14;
            UserRoleLabel.Text = "SelectUserRole";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(UserRoleLabel);
            Controls.Add(CardLabel);
            Controls.Add(PasswordLabel);
            Controls.Add(AddressLabel);
            Controls.Add(EmailLabel);
            Controls.Add(DateOfBirthLabel);
            Controls.Add(NameLabel);
            Controls.Add(RegisterButton);
            Controls.Add(UserRoleComboBox);
            Controls.Add(CardTextBox);
            Controls.Add(PasswordTextBox);
            Controls.Add(AddressTextBox);
            Controls.Add(EmailTextBox);
            Controls.Add(DateTimePicker);
            Controls.Add(NameTextBox);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameTextBox;
        private DateTimePicker DateTimePicker;
        private TextBox EmailTextBox;
        private TextBox AddressTextBox;
        private TextBox PasswordTextBox;
        private TextBox CardTextBox;
        private ComboBox UserRoleComboBox;
        private Button RegisterButton;
        private Label NameLabel;
        private Label DateOfBirthLabel;
        private Label EmailLabel;
        private Label AddressLabel;
        private Label PasswordLabel;
        private Label CardLabel;
        private Label UserRoleLabel;
    }
}