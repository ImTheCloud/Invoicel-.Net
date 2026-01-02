namespace Invoicel.Views
{
    partial class AnalyseScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalyseScreen));
            backBtn = new Button();
            panel3 = new Panel();
            label1 = new Label();
            customersGrid = new DataGridView();
            customersFilterDropdown = new ComboBox();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)customersGrid).BeginInit();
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
            backBtn.Location = new Point(28, 24);
            backBtn.Margin = new Padding(3, 2, 3, 2);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(43, 38);
            backBtn.TabIndex = 20;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.Black;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(backBtn);
            panel3.Location = new Point(-3, -6);
            panel3.Name = "panel3";
            panel3.Size = new Size(1667, 94);
            panel3.TabIndex = 21;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(669, 8);
            label1.Name = "label1";
            label1.Size = new Size(350, 72);
            label1.TabIndex = 3;
            label1.Text = "CUSTOMERS";
            // 
            // customersGrid
            // 
            customersGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            customersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customersGrid.BackgroundColor = SystemColors.Control;
            customersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customersGrid.Location = new Point(170, 171);
            customersGrid.Margin = new Padding(2);
            customersGrid.Name = "customersGrid";
            customersGrid.RowHeadersWidth = 62;
            customersGrid.RowTemplate.Height = 33;
            customersGrid.Size = new Size(1345, 540);
            customersGrid.TabIndex = 22;
            // 
            // customersFilterDropdown
            // 
            customersFilterDropdown.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            customersFilterDropdown.BackColor = Color.WhiteSmoke;
            customersFilterDropdown.FormattingEnabled = true;
            customersFilterDropdown.Location = new Point(677, 118);
            customersFilterDropdown.Margin = new Padding(2);
            customersFilterDropdown.Name = "customersFilterDropdown";
            customersFilterDropdown.Size = new Size(339, 23);
            customersFilterDropdown.TabIndex = 24;
            // 
            // AnalyseScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1664, 775);
            Controls.Add(customersFilterDropdown);
            Controls.Add(customersGrid);
            Controls.Add(panel3);
            Margin = new Padding(1, 2, 1, 2);
            Name = "AnalyseScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Data";
            Load += AnalyseScreen_Load;
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)customersGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button backBtn;
        private Panel panel3;
        private Label label1;
        private DataGridView customersGrid;
        private ComboBox customersFilterDropdown;
    }
}