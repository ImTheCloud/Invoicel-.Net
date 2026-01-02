namespace Invoicel.Views
{
    partial class HistoryScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoryScreen));
            backBtn = new Button();
            label2 = new Label();
            customersDropDown = new ComboBox();
            reportBtn = new Button();
            panel2 = new Panel();
            dateFilterDropdown = new ComboBox();
            dataGrid = new DataGridView();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            SuspendLayout();
            // 
            // backBtn
            // 
            backBtn.AccessibleRole = AccessibleRole.SplitButton;
            backBtn.BackColor = Color.FromArgb(255, 128, 0);
            backBtn.BackgroundImage = (Image)resources.GetObject("backBtn.BackgroundImage");
            backBtn.BackgroundImageLayout = ImageLayout.Stretch;
            backBtn.FlatAppearance.BorderColor = Color.Black;
            backBtn.FlatAppearance.BorderSize = 2;
            backBtn.FlatAppearance.MouseDownBackColor = Color.White;
            backBtn.FlatAppearance.MouseOverBackColor = SystemColors.ActiveCaption;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            backBtn.ForeColor = Color.Navy;
            backBtn.Location = new Point(41, 43);
            backBtn.Margin = new Padding(4, 3, 4, 3);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(61, 63);
            backBtn.TabIndex = 13;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backbtn_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(813, 12);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(349, 106);
            label2.TabIndex = 3;
            label2.Text = "EXPORT";
            // 
            // customersDropDown
            // 
            customersDropDown.Anchor = AnchorStyles.Top;
            customersDropDown.FormattingEnabled = true;
            customersDropDown.Location = new Point(500, 233);
            customersDropDown.Name = "customersDropDown";
            customersDropDown.Size = new Size(298, 33);
            customersDropDown.TabIndex = 16;
            // 
            // reportBtn
            // 
            reportBtn.AccessibleRole = AccessibleRole.SplitButton;
            reportBtn.Anchor = AnchorStyles.Bottom;
            reportBtn.BackColor = Color.FromArgb(255, 128, 0);
            reportBtn.BackgroundImageLayout = ImageLayout.Zoom;
            reportBtn.FlatAppearance.BorderColor = Color.Black;
            reportBtn.FlatAppearance.BorderSize = 2;
            reportBtn.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            reportBtn.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            reportBtn.FlatStyle = FlatStyle.Flat;
            reportBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            reportBtn.ForeColor = SystemColors.ActiveCaptionText;
            reportBtn.Location = new Point(1053, 935);
            reportBtn.Margin = new Padding(4, 3, 4, 3);
            reportBtn.Name = "reportBtn";
            reportBtn.RightToLeft = RightToLeft.No;
            reportBtn.Size = new Size(336, 70);
            reportBtn.TabIndex = 17;
            reportBtn.Text = "CREATE REPORT";
            reportBtn.UseVisualStyleBackColor = false;
            reportBtn.Click += reportBtn_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(backBtn);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(-1, 0);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1923, 143);
            panel2.TabIndex = 18;
            // 
            // dateFilterDropdown
            // 
            dateFilterDropdown.Anchor = AnchorStyles.Top;
            dateFilterDropdown.FormattingEnabled = true;
            dateFilterDropdown.Location = new Point(1149, 233);
            dateFilterDropdown.Name = "dateFilterDropdown";
            dateFilterDropdown.Size = new Size(298, 33);
            dateFilterDropdown.TabIndex = 19;
            // 
            // dataGrid
            // 
            dataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGrid.BackgroundColor = SystemColors.Control;
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid.Location = new Point(340, 313);
            dataGrid.Name = "dataGrid";
            dataGrid.RowHeadersWidth = 62;
            dataGrid.RowTemplate.Height = 33;
            dataGrid.Size = new Size(1270, 569);
            dataGrid.TabIndex = 1;
            // 
            // HistoryScreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1924, 1050);
            Controls.Add(dataGrid);
            Controls.Add(dateFilterDropdown);
            Controls.Add(panel2);
            Controls.Add(reportBtn);
            Controls.Add(customersDropDown);
            Name = "HistoryScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Export Data";
            Load += HistoryScreen_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button backBtn;
        private Label label2;
        private ComboBox customersDropDown;
        private Button reportBtn;
        private Panel panel2;
        private ComboBox dateFilterDropdown;
        private DataGridView dataGrid;
    }
}