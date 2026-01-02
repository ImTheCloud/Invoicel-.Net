namespace Invoicel.Views.Popup
{
    partial class CustomerUpdatePopUp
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
            customerNameLabel = new Label();
            focusCodeInput = new TextBox();
            marginInput = new NumericUpDown();
            updateButton = new Button();
            ((System.ComponentModel.ISupportInitialize)marginInput).BeginInit();
            SuspendLayout();
            // 
            // customerNameLabel
            // 
            customerNameLabel.AutoSize = true;
            customerNameLabel.Location = new Point(228, 61);
            customerNameLabel.Name = "customerNameLabel";
            customerNameLabel.Size = new Size(59, 25);
            customerNameLabel.TabIndex = 0;
            customerNameLabel.Text = "label1";
            // 
            // focusCodeInput
            // 
            focusCodeInput.Location = new Point(148, 115);
            focusCodeInput.Name = "focusCodeInput";
            focusCodeInput.Size = new Size(230, 31);
            focusCodeInput.TabIndex = 1;
            // 
            // marginInput
            // 
            marginInput.Location = new Point(208, 190);
            marginInput.Name = "marginInput";
            marginInput.Size = new Size(91, 31);
            marginInput.TabIndex = 2;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(198, 262);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(112, 34);
            updateButton.TabIndex = 3;
            updateButton.Text = "Update";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // CustomerUpdatePopUp
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 348);
            Controls.Add(updateButton);
            Controls.Add(marginInput);
            Controls.Add(focusCodeInput);
            Controls.Add(customerNameLabel);
            Name = "CustomerUpdatePopUp";
            Text = "Update";
            Load += CustomerUpdatePopUp_Load;
            ((System.ComponentModel.ISupportInitialize)marginInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label customerNameLabel;
        private TextBox focusCodeInput;
        private NumericUpDown marginInput;
        private Button updateButton;
    }
}