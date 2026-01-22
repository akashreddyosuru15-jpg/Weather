using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Weather.Entity;

namespace Weather
{
    public partial class UserLogin : Form
    {
        private readonly AppDbContext _context = new AppDbContext();

        public UserLogin()
        {
            InitializeComponent();
            radTextBoxPassword.UseSystemPasswordChar = true;
            radTextBoxConfirmPassword.UseSystemPasswordChar = true;
            SetupPasswordToggle(radTextBoxPassword);
            SetupPasswordToggle(radTextBoxConfirmPassword);
            EnableAutoWhite(radTextBoxUserId);
            EnableAutoWhite(radTextBoxPassword);
            EnableAutoWhite(radTextBoxConfirmPassword);
        }

        private void radButtonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string loginId = radTextBoxUserId.Text.Trim();
                string password = radTextBoxPassword.Text.Trim();
                string confirmPassword = radTextBoxConfirmPassword.Text.Trim();

                if (!HighlightMandatoryFields())
                {
                    RadMessageBox.Show("All fields are mandatory", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                if (!IsValidUserId(loginId))
                {
                    RadMessageBox.Show("User ID must be alphanumeric only (letters and numbers)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                if (!IsValidPassword(password))
                {
                    RadMessageBox.Show(
                        "Password must:\n" +
                        "- Be 12 or 16 characters long\n" +
                        "- Contain letters, numbers, and special characters",
                        "Invalid Password");
                    return;
                }

                if (password != confirmPassword)
                {
                    RadMessageBox.Show("Password and Confirm Password do not match", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                var user = _context.Users
                   .FirstOrDefault(u => u.LoginId == loginId && u.DeletedDate == null);


                if (user != null)
                {

                    RadMessageBox.Show("Login successful", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    RadMessageBox.Show("Invalid User ID or Password", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error during login: {ex.Message}");
            }
        }

        private void radButtonForgetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                string loginId = radTextBoxUserId.Text.Trim();

                if (string.IsNullOrWhiteSpace(loginId))
                {
                    RadMessageBox.Show("Please enter User ID", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                var user = _context.Users.FirstOrDefault(u => u.LoginId == loginId && u.DeletedDate == null);

                if (user == null)
                {
                    RadMessageBox.Show("User not found or inactive", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                string otp = GenerateOTP();
                user.OTP = otp;
                user.OTPExpiry = DateTime.Now.AddMinutes(10);
                _context.SaveChanges();

                SendOTPToUser(user.LoginId, otp);

                using (var otpForm = new VerifyOTPForm(user))
                {
                    otpForm.ShowDialog();

                    if (otpForm.IsVerified)
                    {
                        using (var changePasswordForm = new ChangePasswordForm(user))
                        {
                            changePasswordForm.ShowDialog();
                        }
                    }
                    else
                    {
                        RadMessageBox.Show("OTP verification failed or cancelled.", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error during forgot password: {ex.Message}");
            }
        }

        private string GenerateOTP(int length = 6)
        {
            try
            {
                Random random = new Random();
                string otp = "";
                for (int i = 0; i < length; i++)
                    otp += random.Next(0, 10);
                return otp;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error Generating OTP: {ex.Message}");
                return "";
            }
        }

        private void SendOTPToUser(string loginId, string otp)
        {
            try
            {
                RadMessageBox.Show($"[Demo] OTP for {loginId}: {otp}");
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error sending OTP: {ex.Message}");
            }
        }
        private bool IsValidUserId(string userId)
        {
            try
            {
                return Regex.IsMatch(userId, @"^[0-9]+$");
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error validating User ID: {ex.Message}");
                return false;
            }
        }

        private bool IsValidPassword(string password)
        {
            try
            {
                if (!(password.Length == 12 || password.Length == 16))
                    return false;

                return Regex.IsMatch(password,
                    @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]+$");
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error validating password: {ex.Message}");
                return false;
            }
        }

        private void radTextBoxUserId_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void SetupPasswordToggle(RadTextBox textBox)
        {
            try
            {
                textBox.UseSystemPasswordChar = false;
                textBox.PasswordChar = '●';

                PictureBox eye = new PictureBox
                {
                    Size = new Size(18, 18),
                    Image = Properties.Resources.eye_open,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent
                };

                bool isVisible = false;

                eye.Click += (s, e) =>
                {
                    isVisible = !isVisible;


                    textBox.PasswordChar = isVisible ? '\0' : '●';

                    eye.Image = isVisible
                        ? Properties.Resources.eye_closed
                        : Properties.Resources.eye_open;

                    textBox.Focus();
                    textBox.SelectionStart = textBox.Text.Length;
                };

                textBox.Parent.Controls.Add(eye);
                eye.BringToFront();

                void PositionEye()
                {
                    eye.Location = new Point(
                        textBox.Right - eye.Width - 6,
                        textBox.Top + (textBox.Height - eye.Height) / 2
                    );
                }

                PositionEye();

                textBox.LocationChanged += (s, e) => PositionEye();
                textBox.SizeChanged += (s, e) => PositionEye();
                textBox.Parent.Resize += (s, e) => PositionEye();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void MarkInvalid(RadTextBox textBox)
        {
            try
            {
                textBox.BackColor = Color.MistyRose;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void MarkValid(RadTextBox textBox)
        {
            try
            {
                textBox.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private bool HighlightMandatoryFields()
        {

            bool valid = true;

            RadTextBox[] fields =
            {
              radTextBoxUserId,
              radTextBoxPassword,
              radTextBoxConfirmPassword
             };

            foreach (var field in fields)
            {
                if (string.IsNullOrWhiteSpace(field.Text))
                {
                    MarkInvalid(field);
                    valid = false;
                }
                else
                {
                    MarkValid(field);
                }
            }

            return valid;
        }

        private void EnableAutoWhite(RadTextBox textBox)
        {
            try
            {
                textBox.TextChanged += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(textBox.Text))
                        MarkValid(textBox);
                };
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


    }
}
