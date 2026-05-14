namespace SubscriptionUI
{
    partial class CustomerActivityLogForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            UserActivityDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)UserActivityDataGridView).BeginInit();
            SuspendLayout();
            // 
            // UserActivityDataGridView
            // 
            UserActivityDataGridView.AllowUserToAddRows = false;
            UserActivityDataGridView.AllowUserToDeleteRows = false;
            UserActivityDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UserActivityDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            UserActivityDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            UserActivityDataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            UserActivityDataGridView.Location = new Point(1, 1);
            UserActivityDataGridView.Name = "UserActivityDataGridView";
            UserActivityDataGridView.ReadOnly = true;
            UserActivityDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UserActivityDataGridView.Size = new Size(1126, 685);
            UserActivityDataGridView.TabIndex = 0;
            UserActivityDataGridView.CellContentClick += UserActivityDataGridView_CellContentClick;
            // 
            // CustomerActivityLogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1128, 688);
            Controls.Add(UserActivityDataGridView);
            Name = "CustomerActivityLogForm";
            Text = "CustomerActivityLogForm";
            ((System.ComponentModel.ISupportInitialize)UserActivityDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView UserActivityDataGridView;
    }
}