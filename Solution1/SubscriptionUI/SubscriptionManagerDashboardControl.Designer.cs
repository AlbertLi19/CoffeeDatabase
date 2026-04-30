namespace SubscriptionUI
{
    partial class SubscriptionManagerDashboardControl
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
            SubscriptionManagerDashboardLabel = new Label();
            AddPricingRuleButton = new Button();
            SuspendLayout();
            // 
            // SubscriptionManagerDashboardLabel
            // 
            SubscriptionManagerDashboardLabel.AutoSize = true;
            SubscriptionManagerDashboardLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubscriptionManagerDashboardLabel.Location = new Point(121, 98);
            SubscriptionManagerDashboardLabel.Name = "SubscriptionManagerDashboardLabel";
            SubscriptionManagerDashboardLabel.Size = new Size(414, 37);
            SubscriptionManagerDashboardLabel.TabIndex = 0;
            SubscriptionManagerDashboardLabel.Text = "Subscription Manager Dashboard";
            // 
            // AddPricingRuleButton
            // 
            AddPricingRuleButton.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddPricingRuleButton.Location = new Point(99, 175);
            AddPricingRuleButton.Name = "AddPricingRuleButton";
            AddPricingRuleButton.Size = new Size(320, 175);
            AddPricingRuleButton.TabIndex = 1;
            AddPricingRuleButton.Text = "Add Pricing Rule";
            AddPricingRuleButton.UseVisualStyleBackColor = true;
            AddPricingRuleButton.Click += AddPricingRuleButton_Click;
            // 
            // SubscriptionManagerDashboardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(AddPricingRuleButton);
            Controls.Add(SubscriptionManagerDashboardLabel);
            Name = "SubscriptionManagerDashboardControl";
            Size = new Size(1220, 827);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SubscriptionManagerDashboardLabel;
        private Button AddPricingRuleButton;
    }
}
