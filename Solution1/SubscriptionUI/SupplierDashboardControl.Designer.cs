namespace SubscriptionUI
{
    partial class SupplierDashboardControl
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
            SupplierDashboardLabel = new Label();
            AddCoffeeButton = new Button();
            SuspendLayout();
            // 
            // SupplierDashboardLabel
            // 
            SupplierDashboardLabel.AutoSize = true;
            SupplierDashboardLabel.Location = new Point(79, 63);
            SupplierDashboardLabel.Name = "SupplierDashboardLabel";
            SupplierDashboardLabel.Size = new Size(110, 15);
            SupplierDashboardLabel.TabIndex = 0;
            SupplierDashboardLabel.Text = "Supplier Dashboard";
            // 
            // AddCoffeeButton
            // 
            AddCoffeeButton.Location = new Point(76, 156);
            AddCoffeeButton.Name = "AddCoffeeButton";
            AddCoffeeButton.Size = new Size(351, 174);
            AddCoffeeButton.TabIndex = 1;
            AddCoffeeButton.Text = "Add Coffee";
            AddCoffeeButton.UseVisualStyleBackColor = true;
            AddCoffeeButton.Click += AddCoffeeButton_Click;
            // 
            // SupplierDashboardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(AddCoffeeButton);
            Controls.Add(SupplierDashboardLabel);
            Name = "SupplierDashboardControl";
            Size = new Size(1030, 586);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SupplierDashboardLabel;
        private Button AddCoffeeButton;
    }
}
