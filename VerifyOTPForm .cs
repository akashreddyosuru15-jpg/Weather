using System;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls;
using Weather.Entity;

namespace Weather
{
    public partial class VerifyOTPForm : Form
    {
        private readonly UserEntity _user;
        private readonly AppDbContext _context = new AppDbContext();

        public bool IsVerified { get; private set; } = false;

        public VerifyOTPForm(UserEntity user)
        {
            try
            {
                InitializeComponent();
                UserDefinedEvents();

                radTextBoxOTP.MaxLength = 6;
                _user = _context.Users.FirstOrDefault(u => u.UserId == user.UserId);
                if (_user == null)
                {
                    RadMessageBox.Show("User not found.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error initializing form: {ex.Message}");
                this.Close();
            }
        }

        private void UserDefinedEvents()
        {
            try
            {
                radTextBoxOTP.KeyPress += RadTextBoxOTP_KeyPress;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void radButtonVerify_Click_1(object sender, EventArgs e)
        {
            try
            {
                string enteredOtp = radTextBoxOTP.Text.Trim();

                if (string.IsNullOrWhiteSpace(enteredOtp))
                {
                    RadMessageBox.Show("Please enter OTP.");
                    return;
                }

                if (_user == null)
                {
                    RadMessageBox.Show("User not found.");
                    return;
                }

                if (!_user.OTPExpiry.HasValue || _user.OTPExpiry < DateTime.Now)
                {
                    RadMessageBox.Show("OTP expired. Please request a new one.");
                    return;
                }

                if (_user.OTP != enteredOtp)
                {
                    RadMessageBox.Show("Invalid OTP. Try again.");
                    return;
                }


                _user.OTP = null;
                _user.OTPExpiry = null;
                _context.SaveChanges();

                IsVerified = true;
                this.Close();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error verifying OTP: {ex.Message}");
            }
        }
        private void RadTextBoxOTP_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))



                    e.Handled = true;
            }

            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


    }
}

