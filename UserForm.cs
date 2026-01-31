using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Weather.Entity;

namespace Weather
{
    public partial class UserForm : Form
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly string editField = "EditData";
        private readonly string deleteField = "DeleteData";

        private readonly string saveField = "SaveData";
        
        private readonly int pageSize = 100;
        private int currentPage = 1;
        private int totalPages = 0;
        private int totalRecords = 0;

        private GridViewRowInfo _editingRow = null;

        private readonly string[] _editableColumns =
        {
             nameof(UserEntity.UserName),
             nameof(UserEntity.Password),
             nameof(UserEntity.ContactNumber),
             nameof(UserEntity.Email)
              };

        private readonly HashSet<string> _editingColumns = new();
        private readonly Dictionary<string, HashSet<string>> _modifiedColumns = new();

        public UserForm()
        {
            InitializeComponent();
            UserDefinedEvents();

            userDefinedEvents();
            ConfigureGridView();
            LoadUserData();
            PopulateModifiedColumnsFromDatabase();
        }

        private void userDefinedEvents()
        {
            EnableAutoWhite(radTextBoxUserId);
            EnableAutoWhite(radTextBoxUserName);
            EnableAutoWhite(radTextBoxPassword);
            EnableAutoWhite(radTextBoxConfirmPassword);
            EnableAutoWhite(radTextBoxContactNumber);
            EnableAutoWhite(radTextBoxEmail);

            SetupPasswordToggle(radTextBoxPassword);
            SetupPasswordToggle(radTextBoxConfirmPassword);

        }
        private void LoadUserData(bool includeDeleted = false)
        {

            try
            {
                radGridViewUserForm.DataSource = null;
                radGridViewUserForm.Rows.Clear();
                radGridViewUserForm.Columns.Clear();

                int skip = (currentPage - 1) * pageSize;

                if (!radCheckBoxIncludeDeletedRows.Checked)
                {
                    totalRecords = _context.Users.Count();
                }
                else
                {
                    totalRecords = _context.Users.Count() + _context.DeleteModifiedUsers.Count();

                }

                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                if (!radCheckBoxIncludeDeletedRows.Checked)
                {
                    var result = _context.Users
                        .AsNoTracking()
                        .OrderBy(u => u.LoginId)
                        .Skip(skip)
                        .Take(pageSize)
                        .ToList();

                    radGridViewUserForm.DataSource = result;
                    HideSensitiveColumns();
                    AddActionColumns();
                    FixActionColumnOrder();
                    return;
                }

                var active = _context.Users
                    .AsNoTracking()
                    .Select(u => new
                    {
                        u.LoginId,
                        u.UserName,
                        u.Password,
                        u.ContactNumber,
                        u.Email,

                        u.CreatedBy,
                        CreatedDate = (DateTime?)u.CreatedDate,
                        u.ModifiedBy,
                        ModifiedDate = (DateTime?)u.ModifiedDate,

                        DeletedBy = (string)null,
                        DeletedDate = (DateTime?)null
                    })
                    .ToList();

                var deleted = _context.DeleteModifiedUsers
                    .AsNoTracking()
                    .Where(d => d.DeletedDate != null)
                    .Select(d => new
                    {
                        d.LoginId,
                        d.UserName,
                        d.Password,
                        d.ContactNumber,
                        d.Email,

                        d.CreatedBy,
                        CreatedDate = (DateTime?)d.CreatedDate,
                        d.ModifiedBy,
                        ModifiedDate = (DateTime?)d.ModifiedDate,

                        d.DeletedBy,
                        DeletedDate = (DateTime?)d.DeletedDate
                    })
                    .ToList();

                var merged = active
                    .Concat(deleted)
                    .OrderBy(x => x.LoginId)
                    .ThenByDescending(x => x.ModifiedDate ?? x.CreatedDate)
                    .ToList();

                var pagedData = merged
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                radGridViewUserForm.DataSource = pagedData;
                HideSensitiveColumns();
                AddActionColumns();
                FixActionColumnOrder();

                foreach (string col in _editableColumns)
                {
                    if (radGridViewUserForm.Columns.Contains(col))
                        radGridViewUserForm.Columns[col].ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(
                    $"Error loading users: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    RadMessageIcon.Error
                );
            }
        }

        private void AddActionColumns()
        {
            try
            {
                if (radGridViewUserForm.Columns.Contains(editField))
                    radGridViewUserForm.Columns.Remove(editField);

                if (radGridViewUserForm.Columns.Contains(deleteField))
                    radGridViewUserForm.Columns.Remove(deleteField);

                radGridViewUserForm.Columns.Add(new GridViewTextBoxColumn(editField)
                {
                    HeaderText = "Edit",
                    Width = 70,
                    ReadOnly = true
                });

                radGridViewUserForm.Columns.Add(new GridViewTextBoxColumn(deleteField)
                {
                    HeaderText = "Delete",
                    Width = 70,
                    ReadOnly = true
                });

                foreach (var row in radGridViewUserForm.Rows)
                {
                    row.Cells[editField].Value = editField;
                    row.Cells[deleteField].Value = deleteField;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }
        private void FixActionColumnOrder()
        {
            try
            {
                radGridViewUserForm.Columns.Move(
                    radGridViewUserForm.Columns[deleteField].Index,
                    radGridViewUserForm.Columns.Count - 1);

                radGridViewUserForm.Columns.Move(
                    radGridViewUserForm.Columns[editField].Index,
                    radGridViewUserForm.Columns.Count - 2);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }

        }
        private void radGridViewUserForm_CellBeginEdit(object sender, GridViewCellCancelEventArgs e)
        {
            try
            {
                if (_editingRow == null)
                {
                    e.Cancel = true;
                    return;
                }

                var row = radGridViewUserForm.Rows[e.RowIndex];

                if (row != _editingRow)
                {
                    e.Cancel = true;
                    return;
                }

                if (!_editableColumns.Contains(e.Column.Name))
                {
                    e.Cancel = true;
                    return;
                }


                e.Cancel = false;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void ConfigureGridView()
        {
            try
            {
                radGridViewUserForm.AutoGenerateColumns = true;
                radGridViewUserForm.Columns.Clear();

                radGridViewUserForm.AllowEditRow = true;

                radGridViewUserForm.AllowAddNewRow = false;
                radGridViewUserForm.AllowDeleteRow = false;

                radGridViewUserForm.MultiSelect = false;
                radGridViewUserForm.EnableAlternatingRowColor = true;
                radGridViewUserForm.SelectionMode = GridViewSelectionMode.FullRowSelect;

                radGridViewUserForm.EnableAlternatingRowColor = false;

                radGridViewUserForm.CellClick += radGridViewUserForm_CellClick;
                radGridViewUserForm.CellBeginEdit += radGridViewUserForm_CellBeginEdit;
                radGridViewUserForm.CellValueChanged += radGridViewUserForm_CellValueChanged;
                radGridViewUserForm.CellFormatting += radGridViewUserForm_CellFormatting;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void CancelEditingRow()
        {
            try
            {
                if (_editingRow == null) return;

                radGridViewUserForm.CancelEdit();


                foreach (string col in _editableColumns)
                    _editingRow.Cells[col].ReadOnly = true;

                _editingRow.Cells[editField].Value = editField;
                _editingRow = null;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void radGridViewUserForm_CellValueChanged(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (_editingRow == null) return;
                if (!_editableColumns.Contains(e.Column.Name)) return;

                string id = _editingRow.Cells[nameof(UserEntity.LoginId)].Value.ToString();

                if (!_modifiedColumns.ContainsKey(id))
                    _modifiedColumns[id] = new HashSet<string>();

                _modifiedColumns[id].Add(e.Column.Name);
                _editingColumns.Add(e.Column.Name);

                radGridViewUserForm.Refresh();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }

        }
        private void radGridViewUserForm_CellFormatting(object sender, CellFormattingEventArgs e)
        {
            try
            {

                if (e.Row is not GridViewDataRowInfo row) return;
                if (e.Column == null) return;

                var cell = e.CellElement;

                cell.BackColor = Color.White;
                cell.ForeColor = Color.Black;
                cell.Font = radGridViewUserForm.Font;
                cell.TextAlignment = ContentAlignment.MiddleLeft;
                cell.Padding = new Padding(4, 0, 4, 0);
                cell.DrawFill = true;
                cell.GradientStyle = GradientStyles.Solid;

                var deletedDateValue = row.Cells[nameof(UserEntity.DeletedDate)]?.Value;
                bool isDeleted = deletedDateValue != null && deletedDateValue is DateTime dt && dt > DateTime.MinValue;

                if (isDeleted)
                {

                    cell.BackColor = Color.LightCoral;
                    cell.ForeColor = Color.White;
                    cell.Font = new Font(cell.Font, FontStyle.Bold);


                    if (e.Column.Name == editField || e.Column.Name == deleteField)
                    {
                        cell.BackColor = Color.Gray;
                        cell.ForeColor = Color.DarkGray;
                        cell.Font = new Font(cell.Font, FontStyle.Regular);
                        cell.TextAlignment = ContentAlignment.MiddleCenter;
                        cell.DrawFill = true;
                    }

                    return;
                }

                string id = row.Cells[nameof(UserEntity.LoginId)]?.Value?.ToString();
                if (string.IsNullOrEmpty(id)) return;


                if (_editingRow == row && _editingColumns.Contains(e.Column.Name))
                {
                    cell.BackColor = Color.Gold;
                    cell.ForeColor = Color.Black;
                    cell.Font = new Font(cell.Font, FontStyle.Bold);
                    return;
                }

                if (_modifiedColumns.TryGetValue(id, out var cols) &&
                    cols.Contains(e.Column.Name))
                {
                    cell.BackColor = Color.SeaGreen;
                    cell.ForeColor = Color.White;
                    cell.Font = new Font(cell.Font, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void PopulateModifiedColumnsFromDatabase()
        {
            try
            {
                _modifiedColumns.Clear();

                var currentUsers = _context.Users.AsNoTracking()
                    .ToDictionary(u => u.LoginId, u => u);

                var histories = _context.DeleteModifiedUsers.AsNoTracking()
                    .GroupBy(h => h.LoginId)
                    .ToList();

                foreach (var group in histories)
                {
                    if (!currentUsers.TryGetValue(group.Key, out var current))
                        continue;

                    var changedCols = new HashSet<string>();

                    foreach (var h in group)
                    {
                        if (h.UserName != current.UserName)
                            changedCols.Add(nameof(UserEntity.UserName));

                        if (h.Password != current.Password)
                            changedCols.Add(nameof(UserEntity.Password));

                        if (h.ContactNumber != current.ContactNumber)
                            changedCols.Add(nameof(UserEntity.ContactNumber));

                        if (h.Email != current.Email)
                            changedCols.Add(nameof(UserEntity.Email));
                    }

                    if (changedCols.Count > 0)
                        _modifiedColumns[group.Key] = changedCols;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void radGridViewUserForm_CellClick(object sender, GridViewCellEventArgs e)
        {
            try
            {

                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                var row = radGridViewUserForm.Rows[e.RowIndex];
                string columnName = radGridViewUserForm.Columns[e.ColumnIndex].Name;
                string loginId = row.Cells[nameof(UserEntity.LoginId)].Value.ToString();

                var deletedDateValue = row.Cells[nameof(UserEntity.DeletedDate)]?.Value;
                bool isDeleted = deletedDateValue != null && deletedDateValue is DateTime dt && dt > DateTime.MinValue;

                if (isDeleted && (columnName == editField) )
                {
                    RadMessageBox.Show("Cannot edit  a deleted record.", "Information", MessageBoxButtons.OK, RadMessageIcon.Info);
                    return;
                }

                if (isDeleted && (columnName == deleteField))
                {

                    RadMessageBox.Show("Cannot delete  a deleted record.", "Information", MessageBoxButtons.OK, RadMessageIcon.Info);
                    return;
                }

                    if (columnName == deleteField)
                    {
                    var user = _context.Users.FirstOrDefault(u => u.LoginId == loginId);
                    if (user == null) return;

                    if (RadMessageBox.Show("Delete this user?", "Confirm",
                        MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;

                    var history = new DeleteModifiedUser
                    {
                        LoginId = user.LoginId,
                        UserName = user.UserName,
                        Password = user.Password,
                        ContactNumber = user.ContactNumber,
                        Email = user.Email,
                        CreatedBy = user.CreatedBy,
                        CreatedDate = user.CreatedDate,
                        DeletedBy = Environment.UserName,
                        DeletedDate = DateTime.Now
                    };

                    _context.DeleteModifiedUsers.Add(history);
                    _context.Users.Remove(user);
                    _context.SaveChanges();

                    LoadUserData();
                    PopulateModifiedColumnsFromDatabase();

                    return;
                }

                if (columnName == editField)
                {
                    if (row.Cells[editField].Value.ToString() == editField)
                    {
                        if (_editingRow != null && _editingRow != row)
                        {
                            var result = RadMessageBox.Show(
                                "You have unsaved changes.\n\nDo you want to discard them and edit another row?",
                                "Unsaved Changes",
                                MessageBoxButtons.YesNo,
                                RadMessageIcon.Question);

                            if (result == DialogResult.No)
                                return;

                            CancelEditingRow();
                        }

                        _editingRow = row;

                        string id = row.Cells[nameof(UserEntity.LoginId)].Value.ToString();

                        if (!_modifiedColumns.ContainsKey(id))
                            _modifiedColumns[id] = new HashSet<string>();

                        foreach (string col in _editableColumns)
                            row.Cells[col].ReadOnly = false;

                        row.Cells[editField].Value = saveField;

                        radGridViewUserForm.CurrentRow = _editingRow;

                        radGridViewUserForm.BeginEdit();
                        return;
                    }


                    if (row.Cells[editField].Value.ToString() == saveField)
                    {

                        radGridViewUserForm.EndEdit();
                        var user = _context.Users.FirstOrDefault(u => u.LoginId == loginId);
                        if (user == null) return;

                        var history = new DeleteModifiedUser
                        {
                            LoginId = user.LoginId,
                            UserName = user.UserName,
                            Password = user.Password,
                            ContactNumber = user.ContactNumber,
                            Email = user.Email,
                            CreatedBy = user.CreatedBy,
                            CreatedDate = user.CreatedDate,
                            ModifiedBy = user.ModifiedBy,
                            ModifiedDate = user.ModifiedDate,

                            DeletedBy = null,
                            DeletedDate = null
                        };

                        _context.DeleteModifiedUsers.Add(history);


                        user.UserName = row.Cells[nameof(UserEntity.UserName)].Value?.ToString();
                        user.Password = row.Cells[nameof(UserEntity.Password)].Value?.ToString();
                        user.ContactNumber = row.Cells[nameof(UserEntity.ContactNumber)].Value?.ToString();
                        user.Email = row.Cells[nameof(UserEntity.Email)].Value?.ToString();

                        user.ModifiedBy = Environment.UserName;
                        user.ModifiedDate = DateTime.Now;


                        _context.SaveChanges();
                        LoadUserData();
                        PopulateModifiedColumnsFromDatabase();
                        radGridViewUserForm.Refresh();

                        _editingColumns.Clear();
                        _editingRow = null;

                        foreach (var col in radGridViewUserForm.Columns)
                        {
                            if (_editableColumns.Contains(col.Name))
                                col.ReadOnly = true;
                        }

                        row.Cells[editField].Value = editField;

                        radGridViewUserForm.TableElement.Update(GridUINotifyAction.Reset);

                        radGridViewUserForm.Refresh();

                        RadMessageBox.Show("User updated successfully!", "Updated");
                    }
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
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

        private void UserDefinedEvents()
        {
            try
            {
                radTextBoxContactNumber.KeyPress += radTextBoxPhone_KeyPress;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void radButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                radTextBoxUserId.Clear();
                radTextBoxUserName.Clear();
                radTextBoxPassword.Clear();
                radTextBoxConfirmPassword.Clear();
                radTextBoxContactNumber.Clear();
                radTextBoxEmail.Clear();
                radTextBoxUserId.Focus();

                radButtonSave.Enabled = true;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void radButtonSave_Click(object sender, EventArgs e)
        {

            try
            {
                string userId = radTextBoxUserId.Text.Trim();
                string userName = radTextBoxUserName.Text.Trim();
                string password = radTextBoxPassword.Text.Trim();
                string confirmPassword = radTextBoxConfirmPassword.Text.Trim();
                string ContactNumber = radTextBoxContactNumber.Text.Trim();
                string email = radTextBoxEmail.Text.Trim();


                if (!HighlightMandatoryFields())
                {

                    RadMessageBox.Show("All fields are mandatory", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }


                if (!IsValidUserId(userId))
                {
                    RadMessageBox.Show("User ID must contain digits only", "Validation", MessageBoxButtons.OK, RadMessageIcon.Error);

                    return;
                }


                if (!IsValidPassword(password))
                {
                    RadMessageBox.Show(
                        "Password must:\n" +
                        "- Be 12 or 16 characters long\n" +
                        "- Contain at least one letter\n" +
                        "- Contain at least one number\n" +
                        "- Contain at least one special character (@$!%*#?&)",
                        "Invalid Password");
                    return;
                }

                if (password != confirmPassword)
                {
                    RadMessageBox.Show("Password and Confirm Password do not match", "Validation", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }


                if (!IsValidContactNumber(ContactNumber))
                {
                    RadMessageBox.Show("Contact number must be exactly 10 digits", "Validation", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }


                if (!IsValidEmail(email))
                {
                    RadMessageBox.Show("Please enter a valid email ", "Validation", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }


                bool exists = _context.Users.Any(u => u.LoginId == userId);
                if (exists)
                {
                    RadMessageBox.Show("User already exists", "Duplicate", MessageBoxButtons.OK, RadMessageIcon.Error
);

                    return;
                }

                var user = new UserEntity

                {
                    LoginId = userId,
                    UserName = userName,
                    Password = password,
                    ContactNumber = ContactNumber,
                    Email = email,
                    CreatedBy = Environment.UserName,
                    CreatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();
                LoadUserData();
                PopulateModifiedColumnsFromDatabase();
                radGridViewUserForm.TableElement.Update(GridUINotifyAction.Reset);

                RadMessageBox.Show("User saved successfully 🎉", "Success", MessageBoxButtons.OK, RadMessageIcon.Info);

            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error saving user: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);

            }
        }


        private bool IsValidContactNumber(string phone)
        {

            return Regex.IsMatch(phone, @"^[0-9]{10}$");
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }

        private void radButtonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string loginId = radTextBoxUserId.Text.Trim();

                if (string.IsNullOrWhiteSpace(loginId))
                {
                    RadMessageBox.Show("Enter User ID to delete", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                var confirm = RadMessageBox.Show("Are you sure you want to delete this user?", "Confirm", MessageBoxButtons.YesNo);

                if (confirm != DialogResult.Yes)
                    return;

                var user = _context.Users.FirstOrDefault(u => u.LoginId == loginId);

                if (user == null)
                {
                    RadMessageBox.Show("User not found", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }

                var history = new DeleteModifiedUser
                {
                    LoginId = user.LoginId,
                    UserName = user.UserName,
                    Password = user.Password,
                    ContactNumber = user.ContactNumber,
                    Email = user.Email,

                    DeletedBy = Environment.UserName,
                    DeletedDate = DateTime.Now
                };

                _context.DeleteModifiedUsers.Add(history);


                _context.Users.Remove(user);


                _context.SaveChanges();
                ClearFields();


                RadMessageBox.Show("User deleted successfully", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);


            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error deleting user: {ex.Message}");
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
        private void radTextBoxPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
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
                RadMessageBox.Show($"Error: {ex.Message}");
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
        private bool HighlightMandatoryFields()
        {
            try
            {
                bool allValid = true;

                RadTextBox[] fields =
                {
                   radTextBoxUserId,
                   radTextBoxUserName,
                   radTextBoxPassword,
                   radTextBoxConfirmPassword,
                   radTextBoxContactNumber,
                   radTextBoxEmail
                     };

                foreach (var field in fields)
                {
                    if (string.IsNullOrWhiteSpace(field.Text))
                    {
                        MarkInvalid(field);
                        allValid = false;
                    }
                    else
                    {
                        MarkValid(field);
                    }
                }

                return allValid;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error: {ex.Message}");
            }
            return false;
        }

        private void ClearFields()
        {
            try
            {
                radTextBoxUserId.Clear();
                radTextBoxUserName.Clear();
                radTextBoxPassword.Clear();
                radTextBoxConfirmPassword.Clear();
                radTextBoxContactNumber.Clear();
                radTextBoxEmail.Clear();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void radGridViewUserForm_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (radGridViewUserForm.CurrentRow == null ||
                    radGridViewUserForm.CurrentRow is GridViewNewRowInfo)
                    return;

                var row = radGridViewUserForm.CurrentRow;

                radTextBoxUserId.Text = row.Cells[nameof(UserEntity.LoginId)]?.Value?.ToString();
                radTextBoxUserName.Text = row.Cells[nameof(UserEntity.UserName)]?.Value?.ToString();
                radTextBoxPassword.Text = row.Cells[nameof(UserEntity.Password)]?.Value?.ToString();
                radTextBoxConfirmPassword.Text = row.Cells[nameof(UserEntity.Password)]?.Value?.ToString();
                radTextBoxContactNumber.Text = row.Cells[nameof(UserEntity.ContactNumber)]?.Value?.ToString();
                radTextBoxEmail.Text = row.Cells[nameof(UserEntity.Email)]?.Value?.ToString();

                radButtonSave.Enabled = false;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error");
            }
        }

        private void radCheckBoxIncludeDeletedRows_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                bool includeDeleted = radCheckBoxIncludeDeletedRows.Checked;
                LoadUserData(includeDeleted);
                PopulateModifiedColumnsFromDatabase();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error filtering users: {ex.Message}", "Error");
            }
        }

        private void radButtonPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                if (radGridViewUserForm.Rows.Count == 0)
                    return;

                var currentRow = radGridViewUserForm.CurrentRow;

                if (currentRow == null || currentRow is GridViewNewRowInfo)
                {
                    radGridViewUserForm.CurrentRow = radGridViewUserForm.Rows[0];
                    return;
                }

                int currentIndex = currentRow.Index;

                if (currentIndex > 0)
                {
                    radGridViewUserForm.CurrentRow = radGridViewUserForm.Rows[currentIndex - 1];
                }
                else
                {
                    RadMessageBox.Show("Already at the first record.", "Info",
                        MessageBoxButtons.OK, RadMessageIcon.Info);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error navigating to previous: {ex.Message}", "Error");
            }
        }

        private void radButtonNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (radGridViewUserForm.Rows.Count == 0)
                    return;

                var currentRow = radGridViewUserForm.CurrentRow;

                if (currentRow == null || currentRow is GridViewNewRowInfo)
                {
                    radGridViewUserForm.CurrentRow = radGridViewUserForm.Rows[0];
                    return;
                }

                int currentIndex = currentRow.Index;

                if (currentIndex < radGridViewUserForm.Rows.Count - 1)
                {
                    radGridViewUserForm.CurrentRow = radGridViewUserForm.Rows[currentIndex + 1];
                }
                else
                {
                    RadMessageBox.Show("Already at the last record.", "Info",
                        MessageBoxButtons.OK, RadMessageIcon.Info);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error navigating to next: {ex.Message}", "Error");
            }
        }
        private void HideSensitiveColumns()
        {
            string[] hiddenColumns =
            {
               "ConfirmPassword",
               "OTP",
               "OTPExpiry"
                   };

            foreach (string colName in hiddenColumns)
            {
                if (radGridViewUserForm.Columns.Contains(colName))
                {
                    radGridViewUserForm.Columns[colName].IsVisible = false;
                }
            }
        }

    }
}

