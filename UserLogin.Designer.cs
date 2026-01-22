namespace Weather
{
    partial class UserLogin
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
            radTextBoxConfirmPassword = new Telerik.WinControls.UI.RadTextBox();
            radLabelConfirmPassword = new Telerik.WinControls.UI.RadLabel();
            radTextBoxPassword = new Telerik.WinControls.UI.RadTextBox();
            radButtonForgetPassword = new Telerik.WinControls.UI.RadButton();
            radButtonLogin = new Telerik.WinControls.UI.RadButton();
            radTextBoxUserId = new Telerik.WinControls.UI.RadTextBox();
            radLabelPassword = new Telerik.WinControls.UI.RadLabel();
            radLabelUserId = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)radPanel1).BeginInit();
            radPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)radTextBoxConfirmPassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radLabelConfirmPassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radTextBoxPassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radButtonForgetPassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radButtonLogin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radTextBoxUserId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radLabelPassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radLabelUserId).BeginInit();
            SuspendLayout();
            // 
            // radPanel1
            // 
            radPanel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            radPanel1.Controls.Add(radTextBoxConfirmPassword);
            radPanel1.Controls.Add(radLabelConfirmPassword);
            radPanel1.Controls.Add(radTextBoxPassword);
            radPanel1.Controls.Add(radButtonForgetPassword);
            radPanel1.Controls.Add(radButtonLogin);
            radPanel1.Controls.Add(radTextBoxUserId);
            radPanel1.Controls.Add(radLabelPassword);
            radPanel1.Controls.Add(radLabelUserId);
            radPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            radPanel1.Location = new System.Drawing.Point(438, 0);
            radPanel1.Name = "radPanel1";
            radPanel1.Size = new System.Drawing.Size(484, 628);
            radPanel1.TabIndex = 0;
            // 
            // radTextBoxConfirmPassword
            // 
            radTextBoxConfirmPassword.Location = new System.Drawing.Point(198, 182);
            radTextBoxConfirmPassword.Name = "radTextBoxConfirmPassword";
            radTextBoxConfirmPassword.Size = new System.Drawing.Size(100, 20);
            radTextBoxConfirmPassword.TabIndex = 8;
            // 
            // radLabelConfirmPassword
            // 
            radLabelConfirmPassword.Location = new System.Drawing.Point(96, 184);
            radLabelConfirmPassword.Name = "radLabelConfirmPassword";
            radLabelConfirmPassword.Size = new System.Drawing.Size(96, 18);
            radLabelConfirmPassword.TabIndex = 7;
            radLabelConfirmPassword.Text = "Confirm Password";
            // 
            // radTextBoxPassword
            // 
            radTextBoxPassword.Location = new System.Drawing.Point(198, 144);
            radTextBoxPassword.Name = "radTextBoxPassword";
            radTextBoxPassword.Size = new System.Drawing.Size(100, 20);
            radTextBoxPassword.TabIndex = 6;
            // 
            // radButtonForgetPassword
            // 
            radButtonForgetPassword.Location = new System.Drawing.Point(260, 236);
            radButtonForgetPassword.Name = "radButtonForgetPassword";
            radButtonForgetPassword.Size = new System.Drawing.Size(110, 24);
            radButtonForgetPassword.TabIndex = 5;
            radButtonForgetPassword.Text = "Forgot password";
            radButtonForgetPassword.Click += radButtonForgetPassword_Click;
            // 
            // radButtonLogin
            // 
            radButtonLogin.Location = new System.Drawing.Point(107, 236);
            radButtonLogin.Name = "radButtonLogin";
            radButtonLogin.Size = new System.Drawing.Size(110, 24);
            radButtonLogin.TabIndex = 4;
            radButtonLogin.Text = "Login";
            radButtonLogin.Click += radButtonLogin_Click;
            // 
            // radTextBoxUserId
            // 
            radTextBoxUserId.Location = new System.Drawing.Point(198, 110);
            radTextBoxUserId.Name = "radTextBoxUserId";
            radTextBoxUserId.Size = new System.Drawing.Size(100, 20);
            radTextBoxUserId.TabIndex = 2;
            radTextBoxUserId.KeyPress += radTextBoxUserId_KeyPress;
            // 
            // radLabelPassword
            // 
            radLabelPassword.Location = new System.Drawing.Point(96, 146);
            radLabelPassword.Name = "radLabelPassword";
            radLabelPassword.Size = new System.Drawing.Size(53, 18);
            radLabelPassword.TabIndex = 1;
            radLabelPassword.Text = "Password";
            // 
            // radLabelUserId
            // 
            radLabelUserId.Location = new System.Drawing.Point(96, 112);
            radLabelUserId.Name = "radLabelUserId";
            radLabelUserId.Size = new System.Drawing.Size(47, 18);
            radLabelUserId.TabIndex = 0;
            radLabelUserId.Text = "User Id :";
            // 
            // UserLogin
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(922, 628);
            Controls.Add(radPanel1);
            Name = "UserLogin";
            Text = "UserLogin";

            ((System.ComponentModel.ISupportInitialize)radPanel1).EndInit();
            radPanel1.ResumeLayout(false);
            radPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)radTextBoxConfirmPassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)radLabelConfirmPassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)radTextBoxPassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)radButtonForgetPassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)radButtonLogin).EndInit();
            ((System.ComponentModel.ISupportInitialize)radTextBoxUserId).EndInit();
            ((System.ComponentModel.ISupportInitialize)radLabelPassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)radLabelUserId).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Telerik.WinControls.UI.RadTextBoxControl radTextBoxControl1;
        private Telerik.WinControls.UI.RadTextBox radTextBoxUserId;
        private Telerik.WinControls.UI.RadLabel radLabelPassword;
        private Telerik.WinControls.UI.RadLabel radLabelUserId;
        private Telerik.WinControls.UI.RadButton radButtonForgetPassword;
        private Telerik.WinControls.UI.RadButton radButtonLogin;
        private Telerik.WinControls.UI.RadTextBox radTextBoxPassword;
        private Telerik.WinControls.UI.RadTextBox radTextBoxConfirmPassword;
        private Telerik.WinControls.UI.RadLabel radLabelConfirmPassword;
    }
}