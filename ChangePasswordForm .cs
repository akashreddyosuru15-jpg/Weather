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
    public partial class ChangePasswordForm : Form
    {
        private readonly UserEntity _user;
        private readonly AppDbContext _context = new AppDbContext();

        public ChangePasswordForm(UserEntity user = null)
        {
            InitializeComponent();

            radTextBoxNewPassword.UseSystemPasswordChar = true;
            radTextBoxConfirmPassword.UseSystemPasswordChar = true;

            userdefinedevents();

            if (user != null)
            {
                _user = _context.Users.FirstOrDefault(u => u.UserId == user.UserId);
            }
        }

        private void userdefinedevents()
        {
            EnableAutoWhite(radTextBoxNewPassword);
            EnableAutoWhite(radTextBoxConfirmPassword);
            SetupPasswordToggle(radTextBoxNewPassword);
            SetupPasswordToggle(radTextBoxConfirmPassword);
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
                textBox.BackColor = Color.Red;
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

        private bool ValidatePasswordFields()
        {
            bool valid = true;

            RadTextBox[] fields =
            {
               radTextBoxNewPassword,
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
        private void radButtonUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                if (_user == null)
                {
                    RadMessageBox.Show("No user loaded!", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                string newPassword = radTextBoxNewPassword.Text.Trim();
                string confirmPassword = radTextBoxConfirmPassword.Text.Trim();
                string contactNumber = radTextBoxContactNumber.Text.Trim();
                string email = radTextBoxEmail.Text.Trim();


                if (!ValidatePasswordFields())
                {
                    RadMessageBox.Show("Password fields are mandatory",
                    "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    RadMessageBox.Show("Password and Confirm Password do not match", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }


                if (!IsValidNewPassword(newPassword))
                {
                    RadMessageBox.Show( "Password must:\n" + "- Be at least 8 characters long\n" + "- Contain letters, numbers, and special characters", "Invalid Password");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(contactNumber) &&!IsValidContactNumber(contactNumber))
                {
                    RadMessageBox.Show( "Contact number must be exactly 10 digits", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

              
                if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
                {
                    RadMessageBox.Show( "Please enter a valid email", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                bool passwordChanged = _user.Password != newPassword;
                bool contactChanged = !string.IsNullOrWhiteSpace(contactNumber)
                && _user.ContactNumber != contactNumber;
                bool emailChanged = !string.IsNullOrWhiteSpace(email)
                && _user.Email != email;

                if (!passwordChanged && !contactChanged && !emailChanged)
                {
                    RadMessageBox.Show("No changes detected",
                    "Info", MessageBoxButtons.OK, RadMessageIcon.Info);
                    return;
                }

                var history = new DeleteModifiedUser
                {
                    LoginId = _user.LoginId,
                    UserName = _user.UserName,
                    Password = _user.Password,
                    ContactNumber = _user.ContactNumber,
                    Email = _user.Email,
                    CreatedBy=Environment.UserName,
                    CreatedDate = DateTime.Now,
                    ModifiedBy = Environment.UserName,
                    ModifiedDate = DateTime.Now
                };
                _context.DeleteModifiedUsers.Add(history);

                if (passwordChanged)
                    _user.Password = newPassword;


                if (contactChanged)
                    _user.ContactNumber = contactNumber;


                if (emailChanged)
                    _user.Email = email;

                _user.ModifiedBy = Environment.UserName;
                _user.ModifiedDate = DateTime.Now;

                _context.SaveChanges();

                RadMessageBox.Show("User information updated successfully ✅", "Success", MessageBoxButtons.OK, RadMessageIcon.Info);
                this.Close();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private bool IsValidContactNumber(string phone)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[0-9]{10}$");
        }


        private bool IsValidEmail(string email)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(
                email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
            );
        }


        private bool IsValidNewPassword(string password)
        {
            try
            {
                if (password.Length < 8)
                    return false;

                return Regex.IsMatch(password,
                    @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&]).+$");
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error validating password: {ex.Message}");
                return false;
            }
        }
    }
}


