namespace SubscriptionUI
{
    partial class ModifySubscriptionForm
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
            SubscriptionComboBox = new ComboBox();
            SelectionStrategyComboBox = new ComboBox();
            BagSizeTextBox = new TextBox();
            DeliveryFrequencyComboBox = new ComboBox();
            SubscriptionActiveCheckBox = new CheckBox();
            ModifySubscriptionButton = new Button();
            SuspendLayout();
            // 
            // SubscriptionComboBox
            // 
            SubscriptionComboBox.FormattingEnabled = true;
            SubscriptionComboBox.Location = new Point(92, 36);
            SubscriptionComboBox.Name = "SubscriptionComboBox";
            SubscriptionComboBox.Size = new Size(902, 23);
            SubscriptionComboBox.TabIndex = 0;
            SubscriptionComboBox.SelectedIndexChanged += SubscriptionComboBox_SelectedIndexChanged;
            // 
            // SelectionStrategyComboBox
            // 
            SelectionStrategyComboBox.FormattingEnabled = true;
            SelectionStrategyComboBox.Location = new Point(95, 96);
            SelectionStrategyComboBox.Name = "SelectionStrategyComboBox";
            SelectionStrategyComboBox.Size = new Size(515, 23);
            SelectionStrategyComboBox.TabIndex = 1;
            // 
            // BagSizeTextBox
            // 
            BagSizeTextBox.Location = new Point(95, 156);
            BagSizeTextBox.Name = "BagSizeTextBox";
            BagSizeTextBox.Size = new Size(317, 23);
            BagSizeTextBox.TabIndex = 2;
            // 
            // DeliveryFrequencyComboBox
            // 
            DeliveryFrequencyComboBox.FormattingEnabled = true;
            DeliveryFrequencyComboBox.Location = new Point(95, 212);
            DeliveryFrequencyComboBox.Name = "DeliveryFrequencyComboBox";
            DeliveryFrequencyComboBox.Size = new Size(366, 23);
            DeliveryFrequencyComboBox.TabIndex = 3;
            // 
            // SubscriptionActiveCheckBox
            // 
            SubscriptionActiveCheckBox.AutoSize = true;
            SubscriptionActiveCheckBox.Location = new Point(107, 282);
            SubscriptionActiveCheckBox.Name = "SubscriptionActiveCheckBox";
            SubscriptionActiveCheckBox.Size = new Size(128, 19);
            SubscriptionActiveCheckBox.TabIndex = 4;
            SubscriptionActiveCheckBox.Text = "Subscription Active";
            SubscriptionActiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // ModifySubscriptionButton
            // 
            ModifySubscriptionButton.Location = new Point(107, 325);
            ModifySubscriptionButton.Name = "ModifySubscriptionButton";
            ModifySubscriptionButton.Size = new Size(288, 78);
            ModifySubscriptionButton.TabIndex = 5;
            ModifySubscriptionButton.Text = "Modify Subscription";
            ModifySubscriptionButton.UseVisualStyleBackColor = true;
            ModifySubscriptionButton.Click += ModifySubscriptionButton_Click;
            // 
            // ModifySubscriptionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1437, 791);
            Controls.Add(ModifySubscriptionButton);
            Controls.Add(SubscriptionActiveCheckBox);
            Controls.Add(DeliveryFrequencyComboBox);
            Controls.Add(BagSizeTextBox);
            Controls.Add(SelectionStrategyComboBox);
            Controls.Add(SubscriptionComboBox);
            Name = "ModifySubscriptionForm";
            Text = "ModifySubscriptionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox SubscriptionComboBox;
        private ComboBox SelectionStrategyComboBox;
        private TextBox BagSizeTextBox;
        private ComboBox DeliveryFrequencyComboBox;
        private CheckBox SubscriptionActiveCheckBox;
        private Button ModifySubscriptionButton;
    }
}