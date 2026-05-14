namespace SubscriptionUI
{
    partial class CustomerDashboardControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CustomerDashboardLabel = new Label();
            AddSubscriptionButton = new Button();
            ModifySubscriptionButton = new Button();
            ShowLogsButton = new Button();
            SuspendLayout();
            // 
            // CustomerDashboardLabel
            // 
            CustomerDashboardLabel.AutoSize = true;
            CustomerDashboardLabel.Location = new Point(58, 43);
            CustomerDashboardLabel.Name = "CustomerDashboardLabel";
            CustomerDashboardLabel.Size = new Size(119, 15);
            CustomerDashboardLabel.TabIndex = 0;
            CustomerDashboardLabel.Text = "Customer Dashboard";
            // 
            // AddSubscriptionButton
            // 
            AddSubscriptionButton.Location = new Point(62, 141);
            AddSubscriptionButton.Name = "AddSubscriptionButton";
            AddSubscriptionButton.Size = new Size(278, 140);
            AddSubscriptionButton.TabIndex = 1;
            AddSubscriptionButton.Text = "Add Subscription";
            AddSubscriptionButton.UseVisualStyleBackColor = true;
            AddSubscriptionButton.Click += AddSubscriptionButton_Click;
            // 
            // ModifySubscriptionButton
            // 
            ModifySubscriptionButton.Location = new Point(402, 145);
            ModifySubscriptionButton.Name = "ModifySubscriptionButton";
            ModifySubscriptionButton.Size = new Size(354, 138);
            ModifySubscriptionButton.TabIndex = 2;
            ModifySubscriptionButton.Text = "Modify Subscription";
            ModifySubscriptionButton.UseVisualStyleBackColor = true;
            ModifySubscriptionButton.Click += ModifySubscriptionButton_Click;
            // 
            // ShowLogsButton
            // 
            ShowLogsButton.Location = new Point(221, 348);
            ShowLogsButton.Name = "ShowLogsButton";
            ShowLogsButton.Size = new Size(344, 164);
            ShowLogsButton.TabIndex = 3;
            ShowLogsButton.Text = "Show User Activity Logs";
            ShowLogsButton.UseVisualStyleBackColor = true;
            ShowLogsButton.Click += ShowLogsButton_Click;
            // 
            // CustomerDashboardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ShowLogsButton);
            Controls.Add(ModifySubscriptionButton);
            Controls.Add(AddSubscriptionButton);
            Controls.Add(CustomerDashboardLabel);
            Name = "CustomerDashboardControl";
            Size = new Size(975, 578);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CustomerDashboardLabel;
        private Button AddSubscriptionButton;
        private Button ModifySubscriptionButton;
        private Button ShowLogsButton;
    }
}
