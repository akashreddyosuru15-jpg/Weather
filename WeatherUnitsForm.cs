using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;


namespace Weather.Entity
{
    public partial class WeatherUnitsForm : Form
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly string editField = "EditData";
        private readonly string deleteField = "DeleteData";
        private readonly string saveField = "SaveData";
        private readonly string deleted = "Deleted";
        private readonly HashSet<string> _editingColumns = new HashSet<string>();


        private string _originalUnit;
        private string _originalUnitType;
        private string _originalUnitSymbol;
        private GridViewRowInfo _editingRow = null;

        private bool _isEditingRow = false;
        private int currentPage = 1;
        private int totalPages = 0;

        private readonly HashSet<string> _editableColumns = new HashSet<string>
         {
           nameof(UnitEntity.Unit),
           nameof(UnitEntity.UnitType),
           nameof(UnitEntity.UnitSymbol)
          };

        private HashSet<int> _modifiedUnitIds = new HashSet<int>();

        private readonly Dictionary<int, HashSet<string>> _modifiedUnitColumns = new Dictionary<int, HashSet<string>>();

        public WeatherUnitsForm()
        {
            try
            {
                InitializeComponent();
                radGridViewUnits.MultiSelect = false;
                radGridViewUnits.SelectionMode = GridViewSelectionMode.FullRowSelect;
                UserDefinedEvents();
                LoadUnits();


            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void LoadModifiedUnitIds()
        {
            _modifiedUnitIds = new HashSet<int>(
                _context.Units
            .AsNoTracking()
            .Where(x => x.ModifiedDate != null && x.DeletedDate == null)
            .Select(x => (int)x.UnitId)
            .ToList()
             );
        }

        private void LoadUnits()
        {
            try
            {
                LoadModifiedUnitIds();
                _isEditingRow = false;
                radGridViewUnits.EndEdit();

                radGridViewUnits.AutoGenerateColumns = true;
                radGridViewUnits.AllowAddNewRow = false;
                radGridViewUnits.AllowDeleteRow = false;
                radGridViewUnits.ReadOnly = true;

                IQueryable<UnitEntity> query;

                if (!radCheckBoxIncludeDeleted.Checked)
                {
                    query = _context.Units.Where(u => u.DeletedDate == null);
                }

                else
                {
                    query = _context.Units;
                }


                radGridViewUnits.DataSource = query

                 .AsNoTracking()
                .ToList();

                SetUiSaveButtonState(true);
                ToggleDeletedColumnsVisibility(radCheckBoxIncludeDeleted.Checked);
                AddActionColumns();
                FixActionColumnOrder();
                LoadModifiedUnitColumns();
                radGridViewUnits.TableElement.Update(GridUINotifyAction.DataChanged);
                radGridViewUnits.Refresh();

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
                radGridViewUnits.CellClick += radGridViewUnits_CellClick;
                radGridViewUnits.CellBeginEdit += RadGridViewWeather_CellBeginEdit;
                radGridViewUnits.RowFormatting += RadGridViewUnits_RowFormatting;
                radGridViewUnits.CellFormatting += RadGridViewUnits_CellFormatting;
                radGridViewUnits.CellValueChanged += RadGridViewUnits_CellValueChanged;


                radTextBoxUnit.KeyPress += AllowOnlyLetters;
                radTextBoxUnitType.KeyPress += AllowOnlyLetters;
                radTextBoxUnitSymbol.KeyPress += AllowLettersAndSymbols_NoNumbers;
                radTextBoxUnit.TextChanged += RequiredField_TextChanged;
                radTextBoxUnitType.TextChanged += RequiredField_TextChanged;
                radTextBoxUnitSymbol.TextChanged += RequiredField_TextChanged;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void RadGridViewUnits_CellValueChanged(object sender, GridViewCellEventArgs e)
        {
            if (_editingRow == null)
                return;

            if (e.Row != _editingRow)
                return;

            if (e.Column == null)
                return;

            if (!_editableColumns.Contains(e.Column.Name))
                return;

            _editingColumns.Add(e.Column.Name);

            radGridViewUnits.Refresh();
        }

        private void RadGridViewWeather_CellBeginEdit(object sender, GridViewCellCancelEventArgs e)
        {


            try
            {
                var row = e.Row;

                if (row.Cells[editField]?.Value?.ToString() != saveField)
                {
                    e.Cancel = true;
                    return;
                }

                if (!_editableColumns.Contains(e.Column.Name))
                {
                    e.Cancel = true;
                    return;
                }

                _editingRow = row;
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                RadMessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void RadGridViewUnits_CellFormatting(object sender, CellFormattingEventArgs e)
        {
            try
            {
                if (!(e.Row is GridViewDataRowInfo row))
                    return;


                e.CellElement.ResetValue(LightVisualElement.BackColorProperty);
                e.CellElement.ResetValue(LightVisualElement.ForeColorProperty);
                e.CellElement.ResetValue(LightVisualElement.FontProperty);


                if (row.Cells[nameof(UnitEntity.DeletedDate)]?.Value != null &&
                    row.Cells[nameof(UnitEntity.DeletedDate)].Value != DBNull.Value)
                    return;


                if (_editingRow == row &&
                    _editingColumns.Contains(e.Column.Name))
                {
                    e.CellElement.DrawFill = true;
                    e.CellElement.BackColor = Color.Yellow;
                    e.CellElement.ForeColor = Color.Black;
                    e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
                    return;
                }

                int unitId = Convert.ToInt32(row.Cells[nameof(UnitEntity.UnitId)].Value);
                if (_modifiedUnitColumns.ContainsKey(unitId) &&
                    _modifiedUnitColumns[unitId].Contains(e.Column.Name))
                {
                    e.CellElement.DrawFill = true;
                    e.CellElement.BackColor = Color.Green;
                    e.CellElement.ForeColor = Color.MistyRose;
                    e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }



        private void CancelEditingRow()
        {
            if (_editingRow == null)
                return;


            _editingRow.Cells[nameof(UnitEntity.Unit)].Value = _originalUnit;
            _editingRow.Cells[nameof(UnitEntity.UnitType)].Value = _originalUnitType;
            _editingRow.Cells[nameof(UnitEntity.UnitSymbol)].Value = _originalUnitSymbol;


            foreach (string col in _editableColumns)
                _editingRow.Cells[col].ReadOnly = true;

            _editingRow.Cells[editField].Value = editField;

            radGridViewUnits.ReadOnly = true;
            radGridViewUnits.EndEdit();
            SetUiSaveButtonState(true);

            _editingRow = null;
            _isEditingRow = false;
        }



        private void FixActionColumnOrder()
        {
            try
            {

                if (radGridViewUnits.Columns.Contains(editField) && radGridViewUnits.Columns.Contains(deleteField))
                {
                    radGridViewUnits.Columns.Move(radGridViewUnits.Columns[deleteField].Index, radGridViewUnits.Columns.Count - 1);

                    radGridViewUnits.Columns.Move(radGridViewUnits.Columns[editField].Index, radGridViewUnits.Columns.Count - 2);
                }
            }
            catch (Exception ex)
            {


                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void AddActionColumns()
        {
            try
            {
                if (radGridViewUnits.Columns.Contains(editField))
                    radGridViewUnits.Columns.Remove(editField);
                if (radGridViewUnits.Columns.Contains(deleteField))
                    radGridViewUnits.Columns.Remove(deleteField);


                var editColumn = new GridViewTextBoxColumn(editField)
                {
                    HeaderText = editField,
                    Width = 70,
                    ReadOnly = true
                };
                radGridViewUnits.Columns.Add(editColumn);


                var deleteColumn = new GridViewTextBoxColumn(deleteField)
                {
                    HeaderText = deleteField,
                    Width = 70,
                    ReadOnly = true
                };
                radGridViewUnits.Columns.Add(deleteColumn);


                foreach (var row in radGridViewUnits.Rows)
                {
                    bool isDeleted =
                        row.Cells[nameof(UnitEntity.DeletedDate)]?.Value != null &&
                        row.Cells[nameof(UnitEntity.DeletedDate)].Value != DBNull.Value;

                    if (isDeleted)
                    {
                        row.Cells[editField].Value = deleted;
                        row.Cells[deleteField].Value = deleted;

                        row.Cells[editField].ReadOnly = true;
                        row.Cells[deleteField].ReadOnly = true;

                        row.Cells[editField].Style.ForeColor = Color.DarkRed;
                        row.Cells[deleteField].Style.ForeColor = Color.DarkRed;
                    }
                    else
                    {
                        row.Cells[editField].Value = editField;
                        row.Cells[deleteField].Value = deleteField;
                    }
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private bool HasGridChanges(GridViewRowInfo row)
        {
            string currentUnit = row.Cells[nameof(UnitEntity.Unit)]?.Value?.ToString()?.Trim();
            string currentUnitType = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString()?.Trim();
            string currentUnitSymbol = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString()?.Trim();

            return
                !string.Equals(_originalUnit, currentUnit, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(_originalUnitType, currentUnitType, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(_originalUnitSymbol, currentUnitSymbol, StringComparison.OrdinalIgnoreCase);
        }

        private void radGridViewUnits_CellClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                var row = radGridViewUnits.Rows[e.RowIndex];
                string columnName = radGridViewUnits.Columns[e.ColumnIndex].Name;

                bool isDeleted =
                    row.Cells[nameof(UnitEntity.DeletedDate)]?.Value != null &&
                    row.Cells[nameof(UnitEntity.DeletedDate)].Value != DBNull.Value;

                var editableColumns = _editableColumns;

                if (columnName == deleteField)
                {
                    if (isDeleted)
                    {
                        RadMessageBox.Show("This record is already deleted.", "Info", MessageBoxButtons.OK, RadMessageIcon.Info);
                        return;
                    }

                    int id = Convert.ToInt32(row.Cells[nameof(UnitEntity.UnitId)].Value);
                    var item = _context.Units.FirstOrDefault(u => u.UnitId == id);
                    if (item == null) return;

                    int unitId = Convert.ToInt32(row.Cells[nameof(UnitEntity.UnitId)].Value);

                    if (RadMessageBox.Show(
                        $"Are you sure you want to delete this unit?\n\nUNIT ID: {unitId}",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        RadMessageIcon.Question) == DialogResult.Yes)

                    {

                        var history = new DeletedModifiedUnit
                        {
                            UnitId = item.UnitId,
                            Unit = item.Unit,
                            UnitType = item.UnitType,
                            UnitSymbol = item.UnitSymbol,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ModifiedBy = item.ModifiedBy,
                            ModifiedDate = item.ModifiedDate,
                            DeletedBy = Environment.UserName,
                            DeletedDate = DateTime.Now
                        };
                        _context.DeletedModifiedUnits.Add(history);


                        item.DeletedBy = Environment.UserName;
                        item.DeletedDate = DateTime.Now;

                        _context.SaveChanges();
                        LoadUnits();

                        RadMessageBox.Show($"Record deleted successfully.\n\nUNIT ID: {unitId}", "Deleted", MessageBoxButtons.OK, RadMessageIcon.Info);
                    }
                    return;
                }


                if (columnName == editField)
                {
                    if (isDeleted)
                    {
                        RadMessageBox.Show("Editing is disabled for deleted records.", "Info", MessageBoxButtons.OK, RadMessageIcon.Info);
                        return;
                    }


                    //if (_isEditingRow && row.Cells[editField].Value?.ToString() != saveField)
                    //{
                    //    RadMessageBox.Show("Finish editing the current row before editing another.", "Info",MessageBoxButtons.OK,RadMessageIcon.Info );
                    //    return;
                    //}

                    if (row.Cells[editField].Value?.ToString() == editField)
                    {
                        if (_editingRow != null && _editingRow != row)
                        {
                            var result = RadMessageBox.Show(
                                "You have unsaved changes.\n\nDo you want to discard them and edit another row?",
                                "Unsaved Changes",
                                MessageBoxButtons.YesNo,
                                RadMessageIcon.Question);

                            if (result == DialogResult.No)
                            {

                                return;
                            }
                            CancelEditingRow();
                        }
                        _editingRow = row;
                        _isEditingRow = true;
                        radGridViewUnits.ReadOnly = false;
                        SetUiSaveButtonState(false);

                        _originalUnit = row.Cells[nameof(UnitEntity.Unit)]?.Value?.ToString();
                        _originalUnitType = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString();
                        _originalUnitSymbol = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString();


                        foreach (string col in editableColumns)
                            row.Cells[col].ReadOnly = false;

                        row.Cells[editField].Value = saveField;
                        radGridViewUnits.CurrentRow = row;
                    }


                    else if (row.Cells[editField].Value?.ToString() == saveField)
                    {
                        if (!HasGridChanges(row))
                        {
                            RadMessageBox.Show("No changes detected. Please modify data before saving.", "Information", MessageBoxButtons.OK, RadMessageIcon.Info);

                            return;
                        }

                        int id = Convert.ToInt32(row.Cells[nameof(UnitEntity.UnitId)].Value);
                        if (!ValidateGridRequiredFields(row))
                        {
                            radGridViewUnits.CurrentRow = row;
                            return;
                        }

                        if (HasDuplicateFromGrid(row, id))
                        {
                            _isEditingRow = false;
                            radGridViewUnits.EndEdit();
                            LoadUnits();

                            return;

                        }


                        var item = _context.Units.FirstOrDefault(u => u.UnitId == id);
                        if (item == null) return;


                        var oldHistory = new DeletedModifiedUnit
                        {
                            UnitId = item.UnitId,
                            Unit = item.Unit,
                            UnitType = item.UnitType,
                            UnitSymbol = item.UnitSymbol,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ModifiedBy = Environment.UserName,
                            ModifiedDate = DateTime.Now,
                            DeletedBy = null,
                            DeletedDate = null
                        };


                        using (var transaction = _context.Database.BeginTransaction())
                        {
                            _context.DeletedModifiedUnits.Add(oldHistory);

                            item.Unit = row.Cells[nameof(UnitEntity.Unit)]?.Value?.ToString()?.Trim();
                            item.UnitType = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString()?.Trim();
                            item.UnitSymbol = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString()?.Trim();
                            item.ModifiedBy = Environment.UserName;
                            item.ModifiedDate = DateTime.Now;

                            _context.SaveChanges();
                            LoadModifiedUnitIds();
                            transaction.Commit();
                        }

                        _editingRow = null;
                        _isEditingRow = false;
                        radGridViewUnits.EndEdit();
                        SetUiSaveButtonState(true);

                        foreach (string col in editableColumns)
                            row.Cells[col].ReadOnly = true;

                        row.Cells[editField].Value = editField;
                        radGridViewUnits.ReadOnly = true;

                        LoadUnits();

                        RadMessageBox.Show("Unit updated successfully!", "Updated", MessageBoxButtons.OK, RadMessageIcon.Info);
                    }
                }
            }

            catch (Exception ex)
            {
                _isEditingRow = false;
                radGridViewUnits.EndEdit();
                SetUiSaveButtonState(true);

                LoadUnits();

                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private bool IsDuplicateUnitSymbol(string unitSymbol, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(unitSymbol))
                    return false;

                unitSymbol = unitSymbol.Trim().ToLower();

                return _context.Units.Any(u =>
                    u.DeletedDate == null &&
                    u.UnitSymbol != null &&
                    u.UnitSymbol.ToLower() == unitSymbol &&
                    (!excludeId.HasValue || u.UnitId != excludeId.Value)
                );
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                return true;
            }
        }

        private bool IsDuplicateUnitTypeAndSymbol(string unitType, string unitSymbol, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(unitType) || string.IsNullOrWhiteSpace(unitSymbol))
                    return false;

                unitType = unitType.Trim().ToLower();
                unitSymbol = unitSymbol.Trim().ToLower();

                return _context.Units.Any(u =>
                    u.DeletedDate == null &&
                    u.UnitType != null &&
                    u.UnitSymbol != null &&
                    u.UnitType.ToLower() == unitType &&
                    u.UnitSymbol.ToLower() == unitSymbol &&
                    (!excludeId.HasValue || u.UnitId != excludeId.Value)
                );
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                return true;
            }
        }

        private bool IsDuplicateUnitType(string unitType, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(unitType))
                    return false;

                unitType = unitType.Trim().ToLower();

                return _context.Units.Any(u =>
                    u.DeletedDate == null &&
                    u.UnitType != null &&
                    u.UnitType.ToLower() == unitType &&
                    (!excludeId.HasValue || u.UnitId != excludeId.Value)
                );
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                return true;
            }
        }

        private bool HasDuplicateFromGrid(GridViewRowInfo row, int id)
        {
            string unitType = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString()?.Trim();
            string unitSymbol = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(unitType) || string.IsNullOrWhiteSpace(unitSymbol))
                return false;

            if (IsDuplicateUnitType(unitType, id))
            {
                RadMessageBox.Show("Unit Type must be unique.", "Duplicate Unit Type", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return true;
            }

            if (IsDuplicateUnitSymbol(unitSymbol, id))
            {
                RadMessageBox.Show("Unit Symbol must be unique.", "Duplicate Symbol", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return true;
            }

            if (IsDuplicateUnitTypeAndSymbol(unitType, unitSymbol, id))
            {
                RadMessageBox.Show("Same Unit Type and Unit Symbol already exist.", "Duplicate Unit", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return true;
            }

            return false;
        }


        private void radCheckBoxIncludeDeleted_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                LoadUnits();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void ToggleDeletedColumnsVisibility(bool includeDeleted)
        {
            try
            {

                if (radGridViewUnits.Columns.Contains(nameof(UnitEntity.DeletedBy)))
                    radGridViewUnits.Columns[nameof(UnitEntity.DeletedBy)].IsVisible = includeDeleted;

                if (radGridViewUnits.Columns.Contains(nameof(UnitEntity.DeletedDate)))
                    radGridViewUnits.Columns[nameof(UnitEntity.DeletedDate)].IsVisible = includeDeleted;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void radButtonSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (_isEditingRow)
                {
                    RadMessageBox.Show("You have unsaved changes in the grid.\nPlease use Grid Save to save those changes.", "Grid Edit In Progress", MessageBoxButtons.OK, RadMessageIcon.Exclamation);

                    return;
                }
                if (!ValidateRequiredFields())
                    return;

                if (IsDuplicateUnitType(radTextBoxUnitType.Text))
                {
                    RadMessageBox.Show("Unit Type must be unique.", "Duplicate Unit Type", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                    return;
                }

                if (IsDuplicateUnitSymbol(radTextBoxUnitSymbol.Text))
                {
                    RadMessageBox.Show("Unit Symbol must be unique.", "Duplicate Symbol", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                    return;
                }

                if (IsDuplicateUnitTypeAndSymbol(
                        radTextBoxUnitType.Text,
                        radTextBoxUnitSymbol.Text))
                {
                    RadMessageBox.Show("Same Unit Type and Unit Symbol already exist.", "Duplicate Unit", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                    return;
                }

                var unit = new UnitEntity
                {
                    Unit = radTextBoxUnit.Text.Trim(),
                    UnitType = radTextBoxUnitType.Text.Trim(),
                    UnitSymbol = radTextBoxUnitSymbol.Text.Trim(),

                    CreatedBy = Environment.UserName,
                    CreatedDate = DateTime.Now,

                    ModifiedBy = null,
                    ModifiedDate = null,
                    DeletedBy = null,
                    DeletedDate = null
                };

                _context.Units.Add(unit);
                _context.SaveChanges();

                LoadUnits();

                RadMessageBox.Show("Unit saved successfully!", "Success", MessageBoxButtons.OK, RadMessageIcon.Info);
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
                radTextBoxUnit.Clear();
                radTextBoxUnitType.Clear();
                radTextBoxUnitSymbol.Clear();
                radTextBoxCreatedBy.Clear();
                radTextBoxCreatedDate.Clear();
                radTextBoxModifiedBy.Clear();
                radTextBoxModifiedDate.Clear();

                SetUiSaveButtonState(true);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private void radButtonNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentPage < totalPages)
                {
                    currentPage++;
                    LoadUnits();
                }
                else
                {
                    RadMessageBox.Show("You are already on the last page!", "Info", MessageBoxButtons.OK, RadMessageIcon.Info);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void radButtonPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentPage > 1)
                {
                    currentPage--;
                    LoadUnits();
                }
                else
                {
                    RadMessageBox.Show("You are already on the first page!", "Info", MessageBoxButtons.OK, RadMessageIcon.Info);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void radGridViewUnits_SelectionChanged(object sender, EventArgs e)
        {
            try
            {

                SetUiSaveButtonState(false);
                if (radGridViewUnits.SelectedRows.Count == 0)
                    return;

                var row = radGridViewUnits.SelectedRows[0] as GridViewDataRowInfo;
                if (row == null)
                    return;

                radTextBoxUnit.Text = row.Cells[nameof(UnitEntity.Unit)]?.Value?.ToString();
                radTextBoxUnitType.Text = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString();
                radTextBoxUnitSymbol.Text = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString();

                radTextBoxCreatedBy.Text = row.Cells[nameof(UnitEntity.CreatedBy)]?.Value?.ToString();

                radTextBoxCreatedDate.Text = row.Cells[nameof(UnitEntity.CreatedDate)]?.Value != null
                    ? Convert.ToDateTime(row.Cells[nameof(UnitEntity.CreatedDate)].Value)
                        .ToString("yyyy-MM-dd HH:mm")
                    : "";

                radTextBoxModifiedBy.Text = row.Cells[nameof(UnitEntity.ModifiedBy)]?.Value?.ToString();

                radTextBoxModifiedDate.Text = row.Cells[nameof(UnitEntity.ModifiedDate)]?.Value != null
                    ? Convert.ToDateTime(row.Cells[nameof(UnitEntity.ModifiedDate)].Value)
                        .ToString("yyyy-MM-dd HH:mm")
                    : "";
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private void AllowOnlyLetters(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (char.IsControl(e.KeyChar))
                    return;

                if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void AllowLettersAndSymbols_NoNumbers(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (char.IsControl(e.KeyChar))
                    return;

                if (char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }
                e.Handled = false;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private bool ValidateRequiredFields()
        {
            try
            {
                bool isValid = true;

                ResetTextBoxStyle(radTextBoxUnit);
                ResetTextBoxStyle(radTextBoxUnitType);
                ResetTextBoxStyle(radTextBoxUnitSymbol);


                if (string.IsNullOrWhiteSpace(radTextBoxUnit.Text))
                {
                    MarkAsInvalid(radTextBoxUnit);
                    isValid = false;
                }


                if (string.IsNullOrWhiteSpace(radTextBoxUnitType.Text))
                {
                    MarkAsInvalid(radTextBoxUnitType);
                    isValid = false;
                }


                if (string.IsNullOrWhiteSpace(radTextBoxUnitSymbol.Text))
                {
                    MarkAsInvalid(radTextBoxUnitSymbol);
                    isValid = false;
                }

                if (!isValid)
                {
                    RadMessageBox.Show("Please fill all required fields", "Validation Error", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                }

                return isValid;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                return false;
            }
        }

        private void MarkAsInvalid(RadTextBox textBox)
        {
            try
            {
                textBox.BackColor = Color.Red;
                textBox.ForeColor = Color.DarkRed;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void ResetTextBoxStyle(RadTextBox textBox)
        {
            try
            {
                textBox.BackColor = Color.White;
                textBox.ForeColor = Color.Black;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void RadGridViewUnits_RowFormatting(object sender, RowFormattingEventArgs e)
        {
            try
            {
                var row = e.RowElement.RowInfo as GridViewDataRowInfo;
                if (row == null) return;

                e.RowElement.ResetValue(LightVisualElement.BackColorProperty);
                e.RowElement.ResetValue(LightVisualElement.ForeColorProperty);
                e.RowElement.ResetValue(LightVisualElement.FontProperty);

                e.RowElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid;


                if (row.Cells[nameof(UnitEntity.DeletedDate)]?.Value != null &&
                    row.Cells[nameof(UnitEntity.DeletedDate)].Value != DBNull.Value)
                {
                    e.RowElement.DrawFill = true;
                    e.RowElement.BackColor = Color.MistyRose;
                    e.RowElement.ForeColor = Color.DarkRed;
                    e.RowElement.Font = new Font(e.RowElement.Font, FontStyle.Italic);
                    return;
                }



            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }



        private bool ValidateGridRequiredFields(GridViewRowInfo row)
        {
            string unit = row.Cells[nameof(UnitEntity.Unit)]?.Value?.ToString();
            string unitType = row.Cells[nameof(UnitEntity.UnitType)]?.Value?.ToString();
            string unitSymbol = row.Cells[nameof(UnitEntity.UnitSymbol)]?.Value?.ToString();

            if (string.IsNullOrWhiteSpace(unit))
            {
                RadMessageBox.Show("Unit cannot be empty.", "Validation Error", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return false;
            }

            if (string.IsNullOrWhiteSpace(unitType))
            {
                RadMessageBox.Show("Unit Type cannot be empty.", "Validation Error", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return false;
            }

            if (string.IsNullOrWhiteSpace(unitSymbol))
            {
                RadMessageBox.Show("Unit Symbol cannot be empty.", "Validation Error", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                return false;
            }

            return true;
        }


        private void RequiredField_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var textBox = sender as RadTextBox;
                if (textBox == null) return;

                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    ResetTextBoxStyle(textBox);
                }
            }

            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void SetUiSaveButtonState(bool enabled)
        {
            radButtonSave.Enabled = enabled;
        }

        private void LoadModifiedUnitColumns()
        {
            try
            {
                _modifiedUnitColumns.Clear();


                var currentUnits = _context.Units
                    .AsNoTracking()
                    .ToDictionary(u => u.UnitId, u => u);


                var histories = _context.DeletedModifiedUnits
                    .AsNoTracking()
                    .GroupBy(h => h.UnitId)
                    .ToList();

                foreach (var group in histories)
                {
                    if (group == null || !group.Any())
                        continue;

                    int unitId = group.Key;


                    UnitEntity current = null;
                    currentUnits.TryGetValue(unitId, out current);


                    if (current == null)
                    {
                        var latestHistory = group
                            .OrderByDescending(h => h.ModifiedDate ?? h.DeletedDate ?? h.CreatedDate)
                            .FirstOrDefault();

                        if (latestHistory != null)
                        {
                            current = new UnitEntity
                            {
                                UnitId = latestHistory.UnitId,
                                Unit = latestHistory.Unit,
                                UnitType = latestHistory.UnitType,
                                UnitSymbol = latestHistory.UnitSymbol
                            };
                        }
                    }

                    if (current == null)
                        continue;

                    var changedCols = new HashSet<string>();


                    foreach (var h in group)
                    {
                        if (h == null)
                            continue;

                        if (h.Unit != current.Unit)
                            changedCols.Add(nameof(UnitEntity.Unit));

                        if (h.UnitType != current.UnitType)
                            changedCols.Add(nameof(UnitEntity.UnitType));

                        if (h.UnitSymbol != current.UnitSymbol)
                            changedCols.Add(nameof(UnitEntity.UnitSymbol));
                    }

                    if (changedCols.Count > 0)
                        _modifiedUnitColumns[unitId] = changedCols;
                }


                _modifiedUnitIds = new HashSet<int>(_modifiedUnitColumns.Keys);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(
                    $"Error while loading modified units:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    RadMessageIcon.Error);
            }
        }



    }
}





