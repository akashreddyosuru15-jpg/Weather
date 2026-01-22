namespace Weather
{
    partial class VerifyOTPForm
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
            radPanel1 = new Telerik.WinControls.UI.RadPanel();
            radTextBoxOTP = new Telerik.WinControls.UI.RadTextBox();
            radButtonVerify = new Telerik.WinControls.UI.RadButton();
            radLabelOTP = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)radPanel1).BeginInit();
            radPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)radTextBoxOTP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radButtonVerify).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radLabelOTP).BeginInit();
            SuspendLayout();
            // 
            // radPanel1
            // 
            radPanel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            radPanel1.Controls.Add(radTextBoxOTP);
            radPanel1.Controls.Add(radButtonVerify);
            radPanel1.Controls.Add(radLabelOTP);
            radPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            radPanel1.Location = new System.Drawing.Point(432, 0);
            radPanel1.Name = "radPanel1";
            radPanel1.Size = new System.Drawing.Size(368, 450);
            radPanel1.TabIndex = 0;
            // 
            // radTextBoxOTP
            // 
            radTextBoxOTP.Location = new System.Drawing.Point(150, 71);
            radTextBoxOTP.Name = "radTextBoxOTP";
            radTextBoxOTP.Size = new System.Drawing.Size(100, 20);
            radTextBoxOTP.TabIndex = 2;
            // 
            // radButtonVerify
            // 
            radButtonVerify.Location = new System.Drawing.Point(113, 149);
            radButtonVerify.Name = "radButtonVerify";
            radButtonVerify.Size = new System.Drawing.Size(110, 24);
            radButtonVerify.TabIndex = 1;
            radButtonVerify.Text = "Verify";
            radButtonVerify.Click += radButtonVerify_Click_1;
            // 
            // radLabelOTP
            // 
            radLabelOTP.Location = new System.Drawing.Point(50, 72);
            radLabelOTP.Name = "radLabelOTP";
            radLabelOTP.Size = new System.Drawing.Size(56, 18);
            radLabelOTP.TabIndex = 0;
            radLabelOTP.Text = "Enter OTP";
            // 
            // VerifyOTPForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(radPanel1);
            Name = "VerifyOTPForm";
            Text = "VerifyOTPForm";
            ((System.ComponentModel.ISupportInitialize)radPanel1).EndInit();
            radPanel1.ResumeLayout(false);
            radPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)radTextBoxOTP).EndInit();
            ((System.ComponentModel.ISupportInitialize)radButtonVerify).EndInit();
            ((System.ComponentModel.ISupportInitialize)radLabelOTP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Telerik.WinControls.UI.RadTextBox radTextBoxOTP;
        private Telerik.WinControls.UI.RadButton radButtonVerify;
        private Telerik.WinControls.UI.RadLabel radLabelOTP;
    }
}