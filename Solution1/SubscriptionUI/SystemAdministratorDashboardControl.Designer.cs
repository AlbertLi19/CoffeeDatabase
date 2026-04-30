namespace SubscriptionUI
{
    partial class SystemAdministratorDashboardControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            AdminLogsDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)AdminLogsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // AdminLogsDataGridView
            // 
            AdminLogsDataGridView.AllowUserToAddRows = false;
            AdminLogsDataGridView.AllowUserToDeleteRows = false;
            AdminLogsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AdminLogsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AdminLogsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            AdminLogsDataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            AdminLogsDataGridView.Dock = DockStyle.Fill;
            AdminLogsDataGridView.Location = new Point(0, 0);
            AdminLogsDataGridView.Name = "AdminLogsDataGridView";
            AdminLogsDataGridView.ReadOnly = true;
            AdminLogsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AdminLogsDataGridView.Size = new Size(1165, 753);
            AdminLogsDataGridView.TabIndex = 0;
            // 
            // SystemAdministratorDashboardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(AdminLogsDataGridView);
            Name = "SystemAdministratorDashboardControl";
            Size = new Size(1165, 753);
            ((System.ComponentModel.ISupportInitialize)AdminLogsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView AdminLogsDataGridView;
    }
}
