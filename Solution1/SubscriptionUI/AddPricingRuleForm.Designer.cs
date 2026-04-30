namespace SubscriptionUI
{
    partial class AddPricingRuleForm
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
            PricingRuleNameTextBox = new TextBox();
            DiscountNumericUpDown = new NumericUpDown();
            StartDateTimePicker = new DateTimePicker();
            EndDateTimePicker = new DateTimePicker();
            AddPricingRuleButton = new Button();
            PricingRuleDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DiscountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PricingRuleDataGridView).BeginInit();
            SuspendLayout();
            // 
            // PricingRuleNameTextBox
            // 
            PricingRuleNameTextBox.Location = new Point(60, 39);
            PricingRuleNameTextBox.Name = "PricingRuleNameTextBox";
            PricingRuleNameTextBox.Size = new Size(153, 23);
            PricingRuleNameTextBox.TabIndex = 0;
            // 
            // DiscountNumericUpDown
            // 
            DiscountNumericUpDown.Location = new Point(60, 95);
            DiscountNumericUpDown.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            DiscountNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DiscountNumericUpDown.Name = "DiscountNumericUpDown";
            DiscountNumericUpDown.Size = new Size(51, 23);
            DiscountNumericUpDown.TabIndex = 1;
            DiscountNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // StartDateTimePicker
            // 
            StartDateTimePicker.Location = new Point(60, 150);
            StartDateTimePicker.Name = "StartDateTimePicker";
            StartDateTimePicker.Size = new Size(200, 23);
            StartDateTimePicker.TabIndex = 2;
            // 
            // EndDateTimePicker
            // 
            EndDateTimePicker.Location = new Point(60, 204);
            EndDateTimePicker.Name = "EndDateTimePicker";
            EndDateTimePicker.Size = new Size(200, 23);
            EndDateTimePicker.TabIndex = 3;
            // 
            // AddPricingRuleButton
            // 
            AddPricingRuleButton.Location = new Point(70, 271);
            AddPricingRuleButton.Name = "AddPricingRuleButton";
            AddPricingRuleButton.Size = new Size(212, 85);
            AddPricingRuleButton.TabIndex = 4;
            AddPricingRuleButton.Text = "Add Pricing Rule";
            AddPricingRuleButton.UseVisualStyleBackColor = true;
            AddPricingRuleButton.Click += AddPricingRuleButton_Click;
            // 
            // PricingRuleDataGridView
            // 
            PricingRuleDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            PricingRuleDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            PricingRuleDataGridView.Location = new Point(355, 3);
            PricingRuleDataGridView.Name = "PricingRuleDataGridView";
            PricingRuleDataGridView.Size = new Size(974, 770);
            PricingRuleDataGridView.TabIndex = 5;
            // 
            // AddPricingRuleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1328, 763);
            Controls.Add(PricingRuleDataGridView);
            Controls.Add(AddPricingRuleButton);
            Controls.Add(EndDateTimePicker);
            Controls.Add(StartDateTimePicker);
            Controls.Add(DiscountNumericUpDown);
            Controls.Add(PricingRuleNameTextBox);
            Name = "AddPricingRuleForm";
            Text = "AddPricingRuleForm";
            ((System.ComponentModel.ISupportInitialize)DiscountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)PricingRuleDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox PricingRuleNameTextBox;
        private NumericUpDown DiscountNumericUpDown;
        private DateTimePicker StartDateTimePicker;
        private DateTimePicker EndDateTimePicker;
        private Button AddPricingRuleButton;
        private DataGridView PricingRuleDataGridView;
    }
}