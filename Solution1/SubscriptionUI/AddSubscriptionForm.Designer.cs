namespace SubscriptionUI
{
    partial class AddSubscriptionForm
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
            SelectionStrategyComboBox = new ComboBox();
            DeliveryFrequencyComboBox = new ComboBox();
            StartDatePicker = new DateTimePicker();
            SubmitAddSubscriptionButton = new Button();
            SelectionStrategyLabel = new Label();
            BagSizeLabel = new Label();
            DeliveryFrequencyLabel = new Label();
            StartDateLabel = new Label();
            BagSizeTextBox = new TextBox();
            SuspendLayout();
            // 
            // SelectionStrategyComboBox
            // 
            SelectionStrategyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SelectionStrategyComboBox.FormattingEnabled = true;
            SelectionStrategyComboBox.Location = new Point(239, 76);
            SelectionStrategyComboBox.Name = "SelectionStrategyComboBox";
            SelectionStrategyComboBox.Size = new Size(274, 23);
            SelectionStrategyComboBox.TabIndex = 0;
            // 
            // DeliveryFrequencyComboBox
            // 
            DeliveryFrequencyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DeliveryFrequencyComboBox.FormattingEnabled = true;
            DeliveryFrequencyComboBox.Location = new Point(245, 221);
            DeliveryFrequencyComboBox.Name = "DeliveryFrequencyComboBox";
            DeliveryFrequencyComboBox.Size = new Size(303, 23);
            DeliveryFrequencyComboBox.TabIndex = 2;
            // 
            // StartDatePicker
            // 
            StartDatePicker.Location = new Point(240, 295);
            StartDatePicker.Name = "StartDatePicker";
            StartDatePicker.Size = new Size(303, 23);
            StartDatePicker.TabIndex = 3;
            // 
            // SubmitAddSubscriptionButton
            // 
            SubmitAddSubscriptionButton.Location = new Point(228, 380);
            SubmitAddSubscriptionButton.Name = "SubmitAddSubscriptionButton";
            SubmitAddSubscriptionButton.Size = new Size(365, 123);
            SubmitAddSubscriptionButton.TabIndex = 5;
            SubmitAddSubscriptionButton.Text = "Add Subscription";
            SubmitAddSubscriptionButton.UseVisualStyleBackColor = true;
            SubmitAddSubscriptionButton.Click += SubmitAddSubscriptionButton_Click;
            // 
            // SelectionStrategyLabel
            // 
            SelectionStrategyLabel.AutoSize = true;
            SelectionStrategyLabel.Location = new Point(85, 84);
            SelectionStrategyLabel.Name = "SelectionStrategyLabel";
            SelectionStrategyLabel.Size = new Size(135, 15);
            SelectionStrategyLabel.TabIndex = 7;
            SelectionStrategyLabel.Text = "Select Selection Strategy";
            // 
            // BagSizeLabel
            // 
            BagSizeLabel.AutoSize = true;
            BagSizeLabel.Location = new Point(97, 141);
            BagSizeLabel.Name = "BagSizeLabel";
            BagSizeLabel.Size = new Size(80, 15);
            BagSizeLabel.TabIndex = 8;
            BagSizeLabel.Text = "Enter Bag Size";
            // 
            // DeliveryFrequencyLabel
            // 
            DeliveryFrequencyLabel.AutoSize = true;
            DeliveryFrequencyLabel.Location = new Point(97, 224);
            DeliveryFrequencyLabel.Name = "DeliveryFrequencyLabel";
            DeliveryFrequencyLabel.Size = new Size(141, 15);
            DeliveryFrequencyLabel.TabIndex = 9;
            DeliveryFrequencyLabel.Text = "Select Delivery Frequency";
            // 
            // StartDateLabel
            // 
            StartDateLabel.AutoSize = true;
            StartDateLabel.Location = new Point(79, 297);
            StartDateLabel.Name = "StartDateLabel";
            StartDateLabel.Size = new Size(92, 15);
            StartDateLabel.TabIndex = 10;
            StartDateLabel.Text = "Select Start Date";
            // 
            // BagSizeTextBox
            // 
            BagSizeTextBox.Location = new Point(253, 144);
            BagSizeTextBox.Name = "BagSizeTextBox";
            BagSizeTextBox.Size = new Size(234, 23);
            BagSizeTextBox.TabIndex = 11;
            // 
            // AddSubscriptionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 734);
            Controls.Add(BagSizeTextBox);
            Controls.Add(StartDateLabel);
            Controls.Add(DeliveryFrequencyLabel);
            Controls.Add(BagSizeLabel);
            Controls.Add(SelectionStrategyLabel);
            Controls.Add(SubmitAddSubscriptionButton);
            Controls.Add(StartDatePicker);
            Controls.Add(DeliveryFrequencyComboBox);
            Controls.Add(SelectionStrategyComboBox);
            Name = "AddSubscriptionForm";
            Text = "AddSubscriptionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox SelectionStrategyComboBox;
        private ComboBox DeliveryFrequencyComboBox;
        private DateTimePicker StartDatePicker;
        private Button SubmitAddSubscriptionButton;
        private Label SelectionStrategyLabel;
        private Label BagSizeLabel;
        private Label DeliveryFrequencyLabel;
        private Label StartDateLabel;
        private TextBox BagSizeTextBox;
    }
}