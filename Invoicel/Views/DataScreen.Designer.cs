namespace Invoicel.Views
{
    partial class DataScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataScreen));
            label1 = new Label();
            backBtn = new Button();
            panel1 = new Panel();
            datePicker = new DateTimePicker();
            panel3 = new Panel();
            uploadSecondBtn = new Button();
            panel4 = new Panel();
            uploadFirstButton = new Button();
            fileNameTwo = new Label();
            fileNameOne = new Label();
            analyseBtn = new Button();
            panel_Image = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(946, 15);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(354, 106);
            label1.TabIndex = 2;
            label1.Text = "IMPORT";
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
            backBtn.Location = new Point(49, 38);
            backBtn.Margin = new Padding(4, 2, 4, 2);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(61, 62);
            backBtn.TabIndex = 10;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.AutoSize = true;
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.Controls.Add(datePicker);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(uploadSecondBtn);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(uploadFirstButton);
            panel1.Controls.Add(fileNameTwo);
            panel1.Controls.Add(fileNameOne);
            panel1.Controls.Add(analyseBtn);
            panel1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            panel1.Location = new Point(307, 192);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1253, 762);
            panel1.TabIndex = 12;
            // 
            // datePicker
            // 
            datePicker.Location = new Point(486, 588);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(300, 37);
            datePicker.TabIndex = 22;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(255, 128, 0);
            panel3.BackgroundImage = (Image)resources.GetObject("panel3.BackgroundImage");
            panel3.BackgroundImageLayout = ImageLayout.Zoom;
            panel3.Location = new Point(783, 358);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(141, 115);
            panel3.TabIndex = 18;
            panel3.Click += uploadSecondBtn_Click;
            // 
            // uploadSecondBtn
            // 
            uploadSecondBtn.AccessibleRole = AccessibleRole.SplitButton;
            uploadSecondBtn.BackColor = Color.FromArgb(255, 128, 0);
            uploadSecondBtn.BackgroundImageLayout = ImageLayout.Zoom;
            uploadSecondBtn.FlatAppearance.BorderColor = Color.Black;
            uploadSecondBtn.FlatAppearance.BorderSize = 2;
            uploadSecondBtn.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            uploadSecondBtn.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            uploadSecondBtn.FlatStyle = FlatStyle.Popup;
            uploadSecondBtn.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            uploadSecondBtn.ForeColor = SystemColors.ActiveCaptionText;
            uploadSecondBtn.ImageAlign = ContentAlignment.TopLeft;
            uploadSecondBtn.Location = new Point(743, 223);
            uploadSecondBtn.Margin = new Padding(4, 2, 4, 2);
            uploadSecondBtn.Name = "uploadSecondBtn";
            uploadSecondBtn.Size = new Size(251, 268);
            uploadSecondBtn.TabIndex = 18;
            uploadSecondBtn.Text = "Upload Services";
            uploadSecondBtn.TextAlign = ContentAlignment.TopCenter;
            uploadSecondBtn.UseVisualStyleBackColor = false;
            uploadSecondBtn.Click += uploadSecondBtn_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(255, 128, 0);
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.BackgroundImageLayout = ImageLayout.Zoom;
            panel4.Location = new Point(341, 358);
            panel4.Margin = new Padding(4, 5, 4, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(141, 115);
            panel4.TabIndex = 17;
            panel4.Click += uploadFirstButton_Click;
            // 
            // uploadFirstButton
            // 
            uploadFirstButton.AccessibleRole = AccessibleRole.SplitButton;
            uploadFirstButton.BackColor = Color.FromArgb(255, 128, 0);
            uploadFirstButton.BackgroundImageLayout = ImageLayout.Zoom;
            uploadFirstButton.FlatAppearance.BorderColor = Color.Black;
            uploadFirstButton.FlatAppearance.BorderSize = 2;
            uploadFirstButton.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            uploadFirstButton.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            uploadFirstButton.FlatStyle = FlatStyle.Popup;
            uploadFirstButton.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            uploadFirstButton.ForeColor = SystemColors.ActiveCaptionText;
            uploadFirstButton.ImageAlign = ContentAlignment.TopLeft;
            uploadFirstButton.Location = new Point(280, 223);
            uploadFirstButton.Margin = new Padding(4, 2, 4, 2);
            uploadFirstButton.Name = "uploadFirstButton";
            uploadFirstButton.Size = new Size(251, 268);
            uploadFirstButton.TabIndex = 16;
            uploadFirstButton.Text = "Upload Billings";
            uploadFirstButton.TextAlign = ContentAlignment.TopCenter;
            uploadFirstButton.UseVisualStyleBackColor = false;
            uploadFirstButton.Click += uploadFirstButton_Click;
            // 
            // fileNameTwo
            // 
            fileNameTwo.AutoSize = true;
            fileNameTwo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            fileNameTwo.ForeColor = Color.Black;
            fileNameTwo.Location = new Point(743, 145);
            fileNameTwo.Margin = new Padding(4, 0, 4, 0);
            fileNameTwo.Name = "fileNameTwo";
            fileNameTwo.Size = new Size(173, 28);
            fileNameTwo.TabIndex = 12;
            fileNameTwo.Text = "No File Imported";
            // 
            // fileNameOne
            // 
            fileNameOne.AutoSize = true;
            fileNameOne.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            fileNameOne.ForeColor = Color.Black;
            fileNameOne.Location = new Point(280, 145);
            fileNameOne.Margin = new Padding(4, 0, 4, 0);
            fileNameOne.Name = "fileNameOne";
            fileNameOne.Size = new Size(173, 28);
            fileNameOne.TabIndex = 11;
            fileNameOne.Text = "No File Imported";
            // 
            // analyseBtn
            // 
            analyseBtn.AccessibleRole = AccessibleRole.SplitButton;
            analyseBtn.BackColor = Color.FromArgb(255, 128, 0);
            analyseBtn.FlatAppearance.BorderColor = Color.Black;
            analyseBtn.FlatAppearance.BorderSize = 2;
            analyseBtn.FlatAppearance.MouseDownBackColor = Color.AliceBlue;
            analyseBtn.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            analyseBtn.FlatStyle = FlatStyle.Flat;
            analyseBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            analyseBtn.ForeColor = SystemColors.ActiveCaptionText;
            analyseBtn.Location = new Point(533, 693);
            analyseBtn.Margin = new Padding(4, 2, 4, 2);
            analyseBtn.Name = "analyseBtn";
            analyseBtn.Size = new Size(214, 67);
            analyseBtn.TabIndex = 7;
            analyseBtn.Text = "IMPORT";
            analyseBtn.UseVisualStyleBackColor = false;
            analyseBtn.Click += analyseBtn_Click;
            // 
            // panel_Image
            // 
            panel_Image.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panel_Image.BackColor = Color.Transparent;
            panel_Image.BackgroundImage = (Image)resources.GetObject("panel_Image.BackgroundImage");
            panel_Image.BackgroundImageLayout = ImageLayout.Zoom;
            panel_Image.Location = new Point(1567, 1578);
            panel_Image.Margin = new Padding(0);
            panel_Image.Name = "panel_Image";
            panel_Image.Size = new Size(350, 78);
            panel_Image.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(backBtn);
            panel2.Location = new Point(-11, 0);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(2301, 142);
            panel2.TabIndex = 19;
            // 
            // DataScreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1924, 1050);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel_Image);
            Margin = new Padding(1, 2, 1, 2);
            Name = "DataScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Import";
            Load += DataScreen_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button backBtn;
        private Panel panel1;
        private Panel panel_Image;
        private Button analyseBtn;
        private Label fileNameTwo;
        private Label fileNameOne;
        private Button uploadSecondBtn;
        private Button uploadFirstButton;
        private Panel panel2;
        private Panel panel4;
        private Button button1;
        private Panel panel3;
        private DateTimePicker datePicker;
    }
}