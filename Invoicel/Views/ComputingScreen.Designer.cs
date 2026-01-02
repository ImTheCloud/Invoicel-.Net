namespace Invoicel.Views
{
    partial class ComputingScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ComputingScreen));
            backBtn = new Button();
            panelForInvoice = new Panel();
            dataGridInvoice = new DataGridView();
            dataGridBilling = new DataGridView();
            saveBtn = new Button();
            panelForBilling = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            progressBarSaving = new ProgressBar();
            panel2 = new Panel();
            label2 = new Label();
            panelForInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridInvoice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridBilling).BeginInit();
            panelForBilling.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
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
            backBtn.ForeColor = Color.FromArgb(255, 128, 0);
            backBtn.Location = new Point(44, 48);
            backBtn.Margin = new Padding(4, 2, 4, 2);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(61, 62);
            backBtn.TabIndex = 11;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // panelForInvoice
            // 
            panelForInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelForInvoice.Controls.Add(dataGridInvoice);
            panelForInvoice.Location = new Point(0, 0);
            panelForInvoice.Margin = new Padding(0, 0, 10, 0);
            panelForInvoice.MaximumSize = new Size(1200, 0);
            panelForInvoice.Name = "panelForInvoice";
            panelForInvoice.Size = new Size(934, 741);
            panelForInvoice.TabIndex = 17;
            // 
            // dataGridInvoice
            // 
            dataGridInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dataGridInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridInvoice.BackgroundColor = SystemColors.Control;
            dataGridInvoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridInvoice.Location = new Point(-1, 2);
            dataGridInvoice.Margin = new Padding(1, 2, 1, 2);
            dataGridInvoice.Name = "dataGridInvoice";
            dataGridInvoice.RowHeadersWidth = 62;
            dataGridInvoice.RowTemplate.Height = 33;
            dataGridInvoice.Size = new Size(934, 737);
            dataGridInvoice.TabIndex = 0;
            // 
            // dataGridBilling
            // 
            dataGridBilling.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridBilling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridBilling.BackgroundColor = SystemColors.Control;
            dataGridBilling.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridBilling.Location = new Point(-9, 2);
            dataGridBilling.Margin = new Padding(1, 2, 1, 2);
            dataGridBilling.Name = "dataGridBilling";
            dataGridBilling.RowHeadersWidth = 62;
            dataGridBilling.RowTemplate.Height = 33;
            dataGridBilling.Size = new Size(1012, 1863);
            dataGridBilling.TabIndex = 19;
            // 
            // saveBtn
            // 
            saveBtn.AccessibleRole = AccessibleRole.SplitButton;
            saveBtn.Anchor = AnchorStyles.Bottom;
            saveBtn.BackColor = Color.FromArgb(255, 128, 0);
            saveBtn.FlatAppearance.BorderColor = Color.Black;
            saveBtn.FlatAppearance.BorderSize = 2;
            saveBtn.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            saveBtn.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            saveBtn.FlatStyle = FlatStyle.Flat;
            saveBtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            saveBtn.ForeColor = SystemColors.ActiveCaptionText;
            saveBtn.Location = new Point(919, 971);
            saveBtn.Margin = new Padding(4, 2, 4, 2);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(294, 68);
            saveBtn.TabIndex = 21;
            saveBtn.Text = "SAVE";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // panelForBilling
            // 
            panelForBilling.Controls.Add(dataGridBilling);
            panelForBilling.Dock = DockStyle.Fill;
            panelForBilling.Location = new Point(954, 0);
            panelForBilling.Margin = new Padding(10, 0, 0, 0);
            panelForBilling.MaximumSize = new Size(1200, 0);
            panelForBilling.Name = "panelForBilling";
            panelForBilling.RightToLeft = RightToLeft.No;
            panelForBilling.Size = new Size(934, 741);
            panelForBilling.TabIndex = 22;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panelForBilling, 1, 0);
            tableLayoutPanel1.Controls.Add(panelForInvoice, 0, 0);
            tableLayoutPanel1.Location = new Point(11, 198);
            tableLayoutPanel1.Margin = new Padding(1, 2, 1, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1888, 741);
            tableLayoutPanel1.TabIndex = 23;
            // 
            // progressBarSaving
            // 
            progressBarSaving.Anchor = AnchorStyles.Bottom;
            progressBarSaving.Location = new Point(919, 971);
            progressBarSaving.Margin = new Padding(1, 2, 1, 2);
            progressBarSaving.Name = "progressBarSaving";
            progressBarSaving.Size = new Size(294, 68);
            progressBarSaving.TabIndex = 24;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(backBtn);
            panel2.Location = new Point(-29, -8);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(2314, 162);
            panel2.TabIndex = 25;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(849, 22);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(515, 106);
            label2.TabIndex = 2;
            label2.Text = "TREATMENT";
            // 
            // ComputingScreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1924, 1050);
            Controls.Add(saveBtn);
            Controls.Add(progressBarSaving);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(1, 2, 1, 2);
            Name = "ComputingScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Save Data";
            panelForInvoice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridInvoice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridBilling).EndInit();
            panelForBilling.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button backBtn;
        private Panel panelForInvoice;
        private DataGridView dataGridInvoice;
        private DataGridView dataGridBilling;
        private Button saveBtn;
        private Panel panelForBilling;
        private TableLayoutPanel tableLayoutPanel1;
        private ProgressBar progressBarSaving;
        private Panel panel2;
        private Label label2;
    }
}