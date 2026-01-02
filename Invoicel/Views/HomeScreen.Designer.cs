namespace Invoicel
{
    partial class Invoicel
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Invoicel));
            historyBtn = new Button();
            label1 = new Label();
            importBtn = new Button();
            analyseBtn = new Button();
            panel1 = new Panel();
            panel5 = new Panel();
            panel4 = new Panel();
            panel2 = new Panel();
            panel_Image = new Panel();
            panel3 = new Panel();
            labelVersionSoftware = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // historyBtn
            // 
            historyBtn.AccessibleRole = AccessibleRole.SplitButton;
            historyBtn.AutoSize = true;
            historyBtn.BackColor = Color.FromArgb(255, 128, 0);
            historyBtn.FlatAppearance.BorderColor = Color.Black;
            historyBtn.FlatAppearance.BorderSize = 2;
            historyBtn.FlatAppearance.MouseDownBackColor = Color.White;
            historyBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            historyBtn.FlatStyle = FlatStyle.Flat;
            historyBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            historyBtn.ForeColor = SystemColors.ActiveCaptionText;
            historyBtn.Location = new Point(111, 402);
            historyBtn.Margin = new Padding(4, 2, 4, 2);
            historyBtn.Name = "historyBtn";
            historyBtn.Size = new Size(241, 82);
            historyBtn.TabIndex = 0;
            historyBtn.Text = "EXPORT";
            historyBtn.UseVisualStyleBackColor = false;
            historyBtn.Click += historyBtn_Click;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(541, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(406, 106);
            label1.TabIndex = 1;
            label1.Text = "INVOICEL";
            // 
            // importBtn
            // 
            importBtn.AccessibleRole = AccessibleRole.SplitButton;
            importBtn.BackColor = Color.FromArgb(255, 128, 0);
            importBtn.FlatAppearance.BorderColor = Color.Black;
            importBtn.FlatAppearance.BorderSize = 2;
            importBtn.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            importBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            importBtn.FlatStyle = FlatStyle.Flat;
            importBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            importBtn.ForeColor = SystemColors.ActiveCaptionText;
            importBtn.Location = new Point(111, 228);
            importBtn.Margin = new Padding(4, 2, 4, 2);
            importBtn.Name = "importBtn";
            importBtn.Size = new Size(241, 82);
            importBtn.TabIndex = 4;
            importBtn.Text = "IMPORT";
            importBtn.UseVisualStyleBackColor = false;
            importBtn.Click += importBtn_Click;
            // 
            // analyseBtn
            // 
            analyseBtn.AccessibleRole = AccessibleRole.SplitButton;
            analyseBtn.AllowDrop = true;
            analyseBtn.BackColor = Color.FromArgb(255, 128, 0);
            analyseBtn.FlatAppearance.BorderColor = Color.Black;
            analyseBtn.FlatAppearance.BorderSize = 2;
            analyseBtn.FlatAppearance.MouseDownBackColor = Color.WhiteSmoke;
            analyseBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            analyseBtn.FlatStyle = FlatStyle.Flat;
            analyseBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            analyseBtn.ForeColor = SystemColors.ActiveCaptionText;
            analyseBtn.Location = new Point(111, 562);
            analyseBtn.Margin = new Padding(4, 2, 4, 2);
            analyseBtn.Name = "analyseBtn";
            analyseBtn.Size = new Size(241, 82);
            analyseBtn.TabIndex = 5;
            analyseBtn.Text = "CUSTOMERS";
            analyseBtn.UseVisualStyleBackColor = false;
            analyseBtn.Click += analyseBtn_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.AutoSize = true;
            panel1.BackColor = SystemColors.Control;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(importBtn);
            panel1.Controls.Add(analyseBtn);
            panel1.Controls.Add(historyBtn);
            panel1.Controls.Add(panel_Image);
            panel1.Location = new Point(516, 248);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(451, 714);
            panel1.TabIndex = 8;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(255, 128, 0);
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.BackgroundImageLayout = ImageLayout.Zoom;
            panel5.Location = new Point(298, 582);
            panel5.Margin = new Padding(4, 5, 4, 5);
            panel5.Name = "panel5";
            panel5.Size = new Size(52, 42);
            panel5.TabIndex = 7;
            panel5.Click += analyseBtn_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(255, 128, 0);
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.BackgroundImageLayout = ImageLayout.Zoom;
            panel4.Location = new Point(292, 242);
            panel4.Margin = new Padding(4, 5, 4, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(44, 52);
            panel4.TabIndex = 7;
            panel4.Click += importBtn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 128, 0);
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Location = new Point(292, 418);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(44, 52);
            panel2.TabIndex = 6;
            panel2.Click += historyBtn_Click;
            // 
            // panel_Image
            // 
            panel_Image.BackColor = Color.Black;
            panel_Image.BackgroundImage = (Image)resources.GetObject("panel_Image.BackgroundImage");
            panel_Image.BackgroundImageLayout = ImageLayout.Stretch;
            panel_Image.Dock = DockStyle.Top;
            panel_Image.Location = new Point(0, 0);
            panel_Image.Margin = new Padding(0);
            panel_Image.Name = "panel_Image";
            panel_Image.Size = new Size(449, 155);
            panel_Image.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.Black;
            panel3.Controls.Add(label1);
            panel3.Location = new Point(-2, 0);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1438, 159);
            panel3.TabIndex = 11;
            panel3.Paint += panel3_Paint;
            // 
            // labelVersionSoftware
            // 
            labelVersionSoftware.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelVersionSoftware.AutoSize = true;
            labelVersionSoftware.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            labelVersionSoftware.ForeColor = Color.White;
            labelVersionSoftware.Location = new Point(12, 982);
            labelVersionSoftware.Name = "labelVersionSoftware";
            labelVersionSoftware.Size = new Size(123, 48);
            labelVersionSoftware.TabIndex = 12;
            labelVersionSoftware.Text = "v1.8.9";
            // 
            // Invoicel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1430, 1045);
            Controls.Add(labelVersionSoftware);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Margin = new Padding(1, 2, 1, 2);
            Name = "Invoicel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += Invoicel_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button historyBtn;
        private Label label1;
        private Button importBtn;
        private Button analyseBtn;
        private Panel panel1;
        private Panel panel3;
        private Panel panel_Image;
        private Panel panel2;
        private Panel panel5;
        private Panel panel4;
        private Label labelVersionSoftware;
    }
}