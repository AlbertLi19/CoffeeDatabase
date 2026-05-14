namespace SubscriptionUI
{
    partial class AddCoffeeForm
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
            components = new System.ComponentModel.Container();
            CoffeeNameTextBox = new TextBox();
            CoffeeOriginTextBox = new TextBox();
            FlavorNotesTextBox = new TextBox();
            AddCoffeeNameLabel = new Label();
            CoffeeOriginLabel = new Label();
            RoastTypeLabel = new Label();
            FlavorNotesLabel = new Label();
            BagSizeLabel = new Label();
            PricePerSizeLabel = new Label();
            RoastTypeComboBox = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            BagSizeTextBox = new TextBox();
            PricePerSizeTextBox = new TextBox();
            AddCoffeeSubmitButton = new Button();
            SuspendLayout();
            // 
            // CoffeeNameTextBox
            // 
            CoffeeNameTextBox.Location = new Point(155, 49);
            CoffeeNameTextBox.Name = "CoffeeNameTextBox";
            CoffeeNameTextBox.Size = new Size(121, 23);
            CoffeeNameTextBox.TabIndex = 0;
            // 
            // CoffeeOriginTextBox
            // 
            CoffeeOriginTextBox.Location = new Point(155, 101);
            CoffeeOriginTextBox.Name = "CoffeeOriginTextBox";
            CoffeeOriginTextBox.Size = new Size(132, 23);
            CoffeeOriginTextBox.TabIndex = 1;
            // 
            // FlavorNotesTextBox
            // 
            FlavorNotesTextBox.Location = new Point(155, 217);
            FlavorNotesTextBox.Multiline = true;
            FlavorNotesTextBox.Name = "FlavorNotesTextBox";
            FlavorNotesTextBox.Size = new Size(237, 74);
            FlavorNotesTextBox.TabIndex = 3;
            // 
            // AddCoffeeNameLabel
            // 
            AddCoffeeNameLabel.AutoSize = true;
            AddCoffeeNameLabel.Location = new Point(27, 49);
            AddCoffeeNameLabel.Name = "AddCoffeeNameLabel";
            AddCoffeeNameLabel.Size = new Size(107, 15);
            AddCoffeeNameLabel.TabIndex = 4;
            AddCoffeeNameLabel.Text = "Enter Coffee Name";
            // 
            // CoffeeOriginLabel
            // 
            CoffeeOriginLabel.AutoSize = true;
            CoffeeOriginLabel.Location = new Point(31, 104);
            CoffeeOriginLabel.Name = "CoffeeOriginLabel";
            CoffeeOriginLabel.Size = new Size(108, 15);
            CoffeeOriginLabel.TabIndex = 5;
            CoffeeOriginLabel.Text = "Enter Coffee Origin";
            // 
            // RoastTypeLabel
            // 
            RoastTypeLabel.AutoSize = true;
            RoastTypeLabel.Location = new Point(31, 155);
            RoastTypeLabel.Name = "RoastTypeLabel";
            RoastTypeLabel.Size = new Size(98, 15);
            RoastTypeLabel.TabIndex = 6;
            RoastTypeLabel.Text = "Select Roast Type";
            // 
            // FlavorNotesLabel
            // 
            FlavorNotesLabel.AutoSize = true;
            FlavorNotesLabel.Location = new Point(31, 220);
            FlavorNotesLabel.Name = "FlavorNotesLabel";
            FlavorNotesLabel.Size = new Size(103, 15);
            FlavorNotesLabel.TabIndex = 7;
            FlavorNotesLabel.Text = "Enter Flavor Notes";
            // 
            // BagSizeLabel
            // 
            BagSizeLabel.AutoSize = true;
            BagSizeLabel.Location = new Point(407, 220);
            BagSizeLabel.Name = "BagSizeLabel";
            BagSizeLabel.Size = new Size(85, 15);
            BagSizeLabel.TabIndex = 8;
            BagSizeLabel.Text = "Enter Bag Sizes";
            // 
            // PricePerSizeLabel
            // 
            PricePerSizeLabel.AutoSize = true;
            PricePerSizeLabel.Location = new Point(37, 329);
            PricePerSizeLabel.Name = "PricePerSizeLabel";
            PricePerSizeLabel.Size = new Size(106, 15);
            PricePerSizeLabel.TabIndex = 9;
            PricePerSizeLabel.Text = "Enter Price Per Size";
            // 
            // RoastTypeComboBox
            // 
            RoastTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            RoastTypeComboBox.FormattingEnabled = true;
            RoastTypeComboBox.Items.AddRange(new object[] { "Light", "Medium", "Dark" });
            RoastTypeComboBox.Location = new Point(155, 152);
            RoastTypeComboBox.Name = "RoastTypeComboBox";
            RoastTypeComboBox.Size = new Size(181, 23);
            RoastTypeComboBox.TabIndex = 11;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // BagSizeTextBox
            // 
            BagSizeTextBox.Location = new Point(515, 217);
            BagSizeTextBox.Multiline = true;
            BagSizeTextBox.Name = "BagSizeTextBox";
            BagSizeTextBox.Size = new Size(238, 74);
            BagSizeTextBox.TabIndex = 13;
            // 
            // PricePerSizeTextBox
            // 
            PricePerSizeTextBox.Location = new Point(155, 329);
            PricePerSizeTextBox.Name = "PricePerSizeTextBox";
            PricePerSizeTextBox.Size = new Size(255, 23);
            PricePerSizeTextBox.TabIndex = 14;
            // 
            // AddCoffeeSubmitButton
            // 
            AddCoffeeSubmitButton.Location = new Point(45, 381);
            AddCoffeeSubmitButton.Name = "AddCoffeeSubmitButton";
            AddCoffeeSubmitButton.Size = new Size(382, 49);
            AddCoffeeSubmitButton.TabIndex = 15;
            AddCoffeeSubmitButton.Text = "Add Coffee";
            AddCoffeeSubmitButton.UseVisualStyleBackColor = true;
            AddCoffeeSubmitButton.Click += AddCoffeeSubmitButton_Click;
            // 
            // AddCoffeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(AddCoffeeSubmitButton);
            Controls.Add(PricePerSizeTextBox);
            Controls.Add(BagSizeTextBox);
            Controls.Add(RoastTypeComboBox);
            Controls.Add(PricePerSizeLabel);
            Controls.Add(BagSizeLabel);
            Controls.Add(FlavorNotesLabel);
            Controls.Add(RoastTypeLabel);
            Controls.Add(CoffeeOriginLabel);
            Controls.Add(AddCoffeeNameLabel);
            Controls.Add(FlavorNotesTextBox);
            Controls.Add(CoffeeOriginTextBox);
            Controls.Add(CoffeeNameTextBox);
            Name = "AddCoffeeForm";
            Text = "AddCoffeeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox CoffeeNameTextBox;
        private TextBox CoffeeOriginTextBox;
        private TextBox FlavorNotesTextBox;
        private Label AddCoffeeNameLabel;
        private Label CoffeeOriginLabel;
        private Label RoastTypeLabel;
        private Label FlavorNotesLabel;
        private Label BagSizeLabel;
        private Label PricePerSizeLabel;
        private ComboBox RoastTypeComboBox;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox BagSizeTextBox;
        private TextBox PricePerSizeTextBox;
        private Button AddCoffeeSubmitButton;
    }
}