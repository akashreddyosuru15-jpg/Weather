using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Weather.Entity;

namespace Weather
{
    public partial class RadForm1 : Telerik.WinControls.UI.RadForm
    {
        private readonly AppDbContext _context = new AppDbContext();
        private readonly int pageSize = 100;
        private int currentPage = 1;
        private int totalPages = 0;
        private int totalRecords = 0;
        private readonly HashSet<string> _editingColumns = new HashSet<string>();


        private readonly string editField = "EditData";
        private readonly string deleteField = "DeleteData";
        private readonly string saveField = "SaveData";
        private readonly string Deleted = "Deleted";

        private GridViewRowInfo _editingRow = null;
        private HashSet<int> _modifiedWeatherIds = new HashSet<int>();


        private decimal _originalHumidity;
        private decimal _originalRainfall;
        private decimal _originalWindSpeed;
        private decimal _originalTemperature;

        private readonly string[] _editableColumns =
            {
                  nameof(WeatherEntity.Humidity),
                  nameof(WeatherEntity.Rainfall),
                  nameof(WeatherEntity.WindSpeed),
                  nameof(WeatherEntity.Temperature)
                     };

        private readonly Dictionary<int, HashSet<string>> _modifiedColumns
            = new Dictionary<int, HashSet<string>>();


        public RadForm1()
        {
            try
            {
                InitializeComponent();
                ConfigureGridView();
                PopulateCodeDropDown();
                UserDefinedEvents();
                LoadWeatherData();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void LoadModifiedWeatherIds()
        {
            _modifiedWeatherIds = _context.Weathers
                .Where(x => x.ModifiedDate != null && x.DeletedDate == null)
                .Select(x => x.WeatherId)
                .Distinct()
                .ToHashSet();
        }

        private void UserDefinedEvents()
        {
            try
            {
                radGridViewWeather.CellClick += radGridViewWeather_CellClick;
                radGridViewWeather.CellBeginEdit += RadGridViewWeather_CellBeginEdit;
                radGridViewWeather.RowFormatting += radGridViewWeather_RowFormatting;
                radGridViewWeather.CellFormatting += radGridViewWeather_CellFormatting;
                radGridViewWeather.CellValueChanged += radGridViewWeather_CellValueChanged;



                radTextBoxHumidity.KeyPress += AllowNumbersOnly;
                radTextBoxTemperature.KeyPress += AllowNumbersOnly;
                radTextBoxRainfall.KeyPress += AllowNumbersOnly;
                radTextBoxWindSpeed.KeyPress += AllowNumbersOnly;
                radTextBoxDescription.KeyPress += AllowAlphabetsOnly;
                radDropDownListCode.KeyPress += AllowAlphaNumericOnly;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void radGridViewWeather_RowFormatting(object sender, RowFormattingEventArgs e)
        {
            var row = e.RowElement.RowInfo as GridViewDataRowInfo;
            if (row == null) return;

            e.RowElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid;


            if (row.Cells[nameof(WeatherEntity.DeletedDate)]?.Value != null &&
                row.Cells[nameof(WeatherEntity.DeletedDate)].Value != DBNull.Value)
            {
                e.RowElement.DrawFill = true;
                e.RowElement.BackColor = Color.MistyRose;
                e.RowElement.ForeColor = Color.DarkRed;
                e.RowElement.Font = new Font(e.RowElement.Font, FontStyle.Italic);
                return;
            }


            e.RowElement.ResetValue(LightVisualElement.BackColorProperty);
            e.RowElement.ResetValue(LightVisualElement.ForeColorProperty);
            e.RowElement.ResetValue(LightVisualElement.FontProperty);
        }

        private void CancelEditingRow()
        {
            if (_editingRow == null)
                return;

            _editingRow.Cells[nameof(WeatherEntity.Humidity)].Value = _originalHumidity;
            _editingRow.Cells[nameof(WeatherEntity.Rainfall)].Value = _originalRainfall;
            _editingRow.Cells[nameof(WeatherEntity.WindSpeed)].Value = _originalWindSpeed;
            _editingRow.Cells[nameof(WeatherEntity.Temperature)].Value = _originalTemperature;


            foreach (string col in _editableColumns)
                _editingRow.Cells[col].ReadOnly = true;


            _editingRow.Cells[editField].Value = editField;

            radGridViewWeather.ReadOnly = true;
            radGridViewWeather.EndEdit();

            _editingRow = null;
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
                }
                else
                {
                    _editingRow = row;

                }
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void PopulateCodeDropDown()
        {
            try
            {
                radDropDownListCode.Items.Clear();

                int totalCodes = 20;
                for (int i = 1; i <= totalCodes; i++)
                {
                    string code = $"W-{i:0000}";
                    radDropDownListCode.Items.Add(new RadListDataItem(code, code));
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void ToggleDeletedColumnsVisibility(bool includeDeleted)
        {
            try
            {

                if (!radCheckBoxIncludeDeletedRows.Checked)
                {
                    if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.DeletedBy)))
                        radGridViewWeather.Columns[nameof(WeatherEntity.DeletedBy)].IsVisible = false;

                    if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.DeletedDate)))
                        radGridViewWeather.Columns[nameof(WeatherEntity.DeletedDate)].IsVisible = false;
                }
                else
                {
                    if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.DeletedBy)))
                        radGridViewWeather.Columns[nameof(WeatherEntity.DeletedBy)].IsVisible = true;

                    if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.DeletedDate)))
                        radGridViewWeather.Columns[nameof(WeatherEntity.DeletedDate)].IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void LoadWeatherData()
        {
            try
            {

                LoadModifiedWeatherIds();
                PopulateModifiedColumnsFromDatabase();

                radGridViewWeather.DataSource = null;
                radGridViewWeather.Rows.Clear();
                radGridViewWeather.Columns.Clear();



                int skip = (currentPage - 1) * pageSize;


                if (!radCheckBoxIncludeDeletedRows.Checked)
                {
                    totalRecords = _context.Weathers.Count();
                }
                else
                {
                    totalRecords = _context.Weathers.Count() + _context.DeletedModifiedWeathers.Count();
                }

                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                if (!radCheckBoxIncludeDeletedRows.Checked)
                {
                    var result = _context.Weathers

                .AsNoTracking()
                .OrderBy(w => w.WeatherId)
                .Skip(skip)
                .Take(pageSize)
                .ToList();


                    radGridViewWeather.DataSource = result;
                    ApplyHeaderWithUnits();
                    AddActionColumns();
                    FixActionColumnOrder();
                    return;
                }

                var active = _context.Weathers
                .Select(w => new
                {
                    WeatherId = (int?)w.WeatherId,
                    w.Code,
                    w.Description,

                    Humidity = (decimal?)w.Humidity,
                    Rainfall = (decimal?)w.Rainfall,
                    WindSpeed = (decimal?)w.WindSpeed,
                    Temperature = (decimal?)w.Temperature,

                    w.CreatedBy,
                    CreatedDate = (DateTime?)w.CreatedDate,
                    w.ModifiedBy,
                    w.ModifiedDate,

                    DeletedBy = (string)null,
                    DeletedDate = (DateTime?)null,

                })
                   .ToList();

                var deleted = _context.DeletedModifiedWeathers
                    .Select(d => new
                    {
                        WeatherId = (int?)d.WeatherId,
                        d.Code,
                        d.Description,

                        Humidity = (decimal?)d.Humidity,
                        Rainfall = (decimal?)d.Rainfall,
                        WindSpeed = (decimal?)d.WindSpeed,
                        Temperature = (decimal?)d.Temperature,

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
                 .Where(x => x != null)
                 .OrderBy(x => x.WeatherId ?? int.MaxValue)
                 .ThenByDescending(x => x.ModifiedDate ?? x.CreatedDate)
                 .ToList();


                var pagedData = merged
                     .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                radGridViewWeather.DataSource = pagedData;


                radGridViewWeather.DataSource = merged
                   .Skip(skip)
                   .Take(pageSize)
                   .ToList();

                ApplyHeaderWithUnits();
                AddActionColumns();
                FixActionColumnOrder();


                foreach (string col in _editableColumns)
                {
                    if (radGridViewWeather.Columns.Contains(col))
                        radGridViewWeather.Columns[col].ReadOnly = true;
                }

                ToggleDeletedColumnsVisibility(radCheckBoxIncludeDeletedRows.Checked);



            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private void FixActionColumnOrder()
        {
            try
            {
                if (radGridViewWeather.Columns.Contains(editField) && radGridViewWeather.Columns.Contains(deleteField))
                {
                    radGridViewWeather.Columns.Move(radGridViewWeather.Columns[deleteField].Index, radGridViewWeather.Columns.Count - 1);

                    radGridViewWeather.Columns.Move(radGridViewWeather.Columns[editField].Index, radGridViewWeather.Columns.Count - 2);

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
                if (radGridViewWeather.Columns.Contains(editField))
                    radGridViewWeather.Columns.Remove(editField);
                if (radGridViewWeather.Columns.Contains(deleteField))
                    radGridViewWeather.Columns.Remove(deleteField);


                var editColumn = new GridViewTextBoxColumn(editField)
                {
                    HeaderText = editField,
                    Width = 70,
                    ReadOnly = true
                };
                radGridViewWeather.Columns.Add(editColumn);


                var deleteColumn = new GridViewTextBoxColumn(deleteField)
                {
                    HeaderText = deleteField,
                    Width = 70,
                    ReadOnly = true
                };
                radGridViewWeather.Columns.Add(deleteColumn);


                foreach (var row in radGridViewWeather.Rows)
                {
                    bool isDeleted =
                        row.Cells[nameof(WeatherEntity.DeletedDate)]?.Value != null &&
                        row.Cells[nameof(WeatherEntity.DeletedDate)].Value != DBNull.Value;

                    if (isDeleted)
                    {
                        row.Cells[editField].Value = Deleted;
                        row.Cells[deleteField].Value = Deleted;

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

        private void ConfigureGridView()
        {
            try
            {
                radGridViewWeather.AutoGenerateColumns = true;
                radGridViewWeather.Columns.Clear();

                radGridViewWeather.AllowEditRow = true;

                radGridViewWeather.AllowAddNewRow = false;
                radGridViewWeather.AllowDeleteRow = false;

                radGridViewWeather.MultiSelect = false;
                radGridViewWeather.EnableAlternatingRowColor = true;
                radGridViewWeather.SelectionMode = GridViewSelectionMode.FullRowSelect;

                radGridViewWeather.EnableAlternatingRowColor = false;

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }


        private void ApplyHeaderWithUnits()
        {
            try
            {
                var tempUnit = _context.Units.FirstOrDefault(u => u.Unit == "Temperature")?.UnitSymbol;
                var humidityUnit = _context.Units.FirstOrDefault(u => u.Unit == "Humidity")?.UnitSymbol;
                var windUnit = _context.Units.FirstOrDefault(u => u.Unit == "WindSpeed")?.UnitSymbol;
                var rainUnit = _context.Units.FirstOrDefault(u => u.Unit == "Rainfall")?.UnitSymbol;

                if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.Humidity)))
                    radGridViewWeather.Columns[nameof(WeatherEntity.Humidity)].HeaderText = $"Humidity({humidityUnit})";

                if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.Rainfall)))
                    radGridViewWeather.Columns[nameof(WeatherEntity.Rainfall)].HeaderText = $"Rainfall({rainUnit})";

                if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.WindSpeed)))
                    radGridViewWeather.Columns[nameof(WeatherEntity.WindSpeed)].HeaderText = $"Wind Speed({windUnit})";

                if (radGridViewWeather.Columns.Contains(nameof(WeatherEntity.Temperature)))
                    radGridViewWeather.Columns[nameof(WeatherEntity.Temperature)].HeaderText = $"Temperature({tempUnit})";
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void radGridViewWeather_CellClick(object sender, GridViewCellEventArgs e)
        {

            try
            {
                if (e.RowIndex < 0) return;

                var row = radGridViewWeather.Rows[e.RowIndex];
                if (e.ColumnIndex < 0)
                    return;

                string columnName = radGridViewWeather.Columns[e.ColumnIndex].Name;

                bool isDeleted = row.Cells[nameof(WeatherEntity.DeletedDate)].Value != DBNull.Value &&
                                 row.Cells[nameof(WeatherEntity.DeletedDate)].Value != null;

                string[] editableColumns = { nameof(WeatherEntity.Humidity), nameof(WeatherEntity.Rainfall), nameof(WeatherEntity.WindSpeed), nameof(WeatherEntity.Temperature) };

                if (columnName == deleteField)
                {

                    if (isDeleted)
                    {
                        RadMessageBox.Show("This record is already deleted.", "Info", MessageBoxButtons.OK, RadMessageIcon.Error);
                        return;
                    }

                    int id = Convert.ToInt32(row.Cells[nameof(WeatherEntity.WeatherId)].Value);
                    var item = _context.Weathers.FirstOrDefault(w => w.WeatherId == id);
                    if (item == null) return;


                    int weatherId = Convert.ToInt32(row.Cells[nameof(WeatherEntity.WeatherId)].Value);
                    if (RadMessageBox.Show($"Are you sure you want to delete this record?\n\nWeather ID: {weatherId}", "Confirm Delete", MessageBoxButtons.YesNo, RadMessageIcon.Question) == DialogResult.Yes)

                    {

                        var deleted = new DeletedModifiedWeather
                        {
                            WeatherId = item.WeatherId,
                            Code = item.Code,
                            Description = item.Description,
                            Temperature = item.Temperature,
                            Humidity = item.Humidity,
                            Rainfall = item.Rainfall,
                            WindSpeed = item.WindSpeed,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            DeletedBy = Environment.UserName,
                            DeletedDate = DateTime.Now

                        };

                        _context.DeletedModifiedWeathers.Add(deleted);


                        var entity = _context.Weathers.Find(item.WeatherId);
                        if (entity != null)
                            _context.Weathers.Remove(entity);

                        _context.SaveChanges();

                        LoadWeatherData();
                        RadMessageBox.Show($"Record deleted successfully.\n\nWeather ID: {weatherId}", "Deleted", MessageBoxButtons.OK, RadMessageIcon.Info);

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
                                return;

                            CancelEditingRow();
                        }

                        _editingRow = row;
                        int weatherId = Convert.ToInt32(row.Cells[nameof(WeatherEntity.WeatherId)].Value);


                        if (!_modifiedColumns.ContainsKey(weatherId))
                        {
                            _modifiedColumns[weatherId] = new HashSet<string>();
                        }

                        radGridViewWeather.ReadOnly = false;

                        _originalHumidity = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Humidity)].Value ?? 0);
                        _originalRainfall = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Rainfall)].Value ?? 0);
                        _originalWindSpeed = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.WindSpeed)].Value ?? 0);
                        _originalTemperature = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Temperature)].Value ?? 0);

                        foreach (string col in editableColumns)
                            row.Cells[col].ReadOnly = false;

                        row.Cells[editField].Value = saveField;
                        radGridViewWeather.CurrentRow = row;
                    }

                    else if (row.Cells[editField].Value?.ToString() == saveField)
                    {
                        int id = Convert.ToInt32(row.Cells[nameof(WeatherEntity.WeatherId)].Value);
                        var item = _context.Weathers.FirstOrDefault(w => w.WeatherId == id);
                        if (item == null) return;

                        if (isDeleted)
                        {
                            RadMessageBox.Show("Cannot edit a deleted row.", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
                            return;
                        }

                        var history = new DeletedModifiedWeather
                        {
                            WeatherId = item.WeatherId,
                            Code = item.Code,
                            Description = item.Description,
                            Humidity = item.Humidity,
                            Rainfall = item.Rainfall,
                            WindSpeed = item.WindSpeed,
                            Temperature = item.Temperature,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ModifiedBy = Environment.UserName,
                            ModifiedDate = DateTime.Now,
                            DeletedBy = null,
                            DeletedDate = null
                        };
                        _context.DeletedModifiedWeathers.Add(history);


                        item.Humidity = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Humidity)].Value ?? 0);
                        item.Rainfall = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Rainfall)].Value ?? 0);
                        item.WindSpeed = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.WindSpeed)].Value ?? 0);
                        item.Temperature = Convert.ToDecimal(row.Cells[nameof(WeatherEntity.Temperature)].Value ?? 0);
                        item.ModifiedBy = Environment.UserName;
                        item.ModifiedDate = DateTime.Now;




                        _context.SaveChanges();

                        _editingColumns.Clear();

                        _editingRow = null;


                        radGridViewWeather.Refresh();

                        LoadModifiedWeatherIds();
                        _modifiedWeatherIds.Add(id);

                        if (!_modifiedColumns.ContainsKey(id))
                            _modifiedColumns[id] = new HashSet<string>();

                        foreach (string col in editableColumns)
                            _modifiedColumns[id].Add(col);

                        _editingRow = null;
                        foreach (string col in editableColumns)
                            row.Cells[col].ReadOnly = true;
                        row.Cells[editField].Value = editField;
                        radGridViewWeather.ReadOnly = true;

                        RadMessageBox.Show("Record updated successfully!", "Updated", MessageBoxButtons.OK, RadMessageIcon.Info);

                    }
                }

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void radCheckBoxIncludeDeletedRows_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {

                currentPage = 1;
                LoadWeatherData();

                ToggleDeletedColumnsVisibility(radCheckBoxIncludeDeletedRows.Checked);

                if (radCheckBoxIncludeDeletedRows.Checked)
                {
                    int deletedCount = _context.DeletedModifiedWeathers.Count();
                    if (deletedCount > 0)
                    {
                    }
                }
                else
                {

                    RadMessageBox.Show("Showing only active records.", "View Updated", MessageBoxButtons.OK, RadMessageIcon.Info);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void radButtonNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentPage < totalPages)
                {
                    currentPage++;
                    LoadWeatherData();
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
                    LoadWeatherData();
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




        private void radGridViewWeather_SelectionChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (radGridViewWeather.CurrentRow == null || radGridViewWeather.CurrentRow is GridViewNewRowInfo)
                {
                    radButtonSave.Enabled = false;
                    return;
                }


                radButtonSave.Enabled = false;

                var row = radGridViewWeather.CurrentRow;
                var tempUnit = _context.Units.FirstOrDefault(u => u.Unit == nameof(WeatherEntity.Temperature))?.UnitSymbol;
                var humidityUnit = _context.Units.FirstOrDefault(u => u.Unit == nameof(WeatherEntity.Humidity))?.UnitSymbol;
                var windUnit = _context.Units.FirstOrDefault(u => u.Unit == nameof(WeatherEntity.WindSpeed))?.UnitSymbol;
                var rainUnit = _context.Units.FirstOrDefault(u => u.Unit == nameof(WeatherEntity.Rainfall))?.UnitSymbol;


                string code = row.Cells[nameof(WeatherEntity.Code)]?.Value?.ToString();

                if (!string.IsNullOrEmpty(code))
                {
                    var item = radDropDownListCode.Items.FirstOrDefault(i => i.Value.ToString() == code);
                    if (item != null)
                        radDropDownListCode.SelectedItem = item;
                    else
                        radDropDownListCode.SelectedIndex = -1;
                }

                radTextBoxDescription.Text = row.Cells[nameof(WeatherEntity.Description)]?.Value?.ToString();
                radTextBoxHumidity.Text = row.Cells[nameof(WeatherEntity.Humidity)]?.Value?.ToString();
                radTextBoxRainfall.Text = row.Cells[nameof(WeatherEntity.Rainfall)]?.Value?.ToString();
                radTextBoxWindSpeed.Text = row.Cells[nameof(WeatherEntity.WindSpeed)]?.Value?.ToString();
                radTextBoxTemperature.Text = row.Cells[nameof(WeatherEntity.Temperature)]?.Value?.ToString();

                radTextBoxCreatedBy.Text = row.Cells[nameof(WeatherEntity.CreatedBy)]?.Value?.ToString();
                radTextBoxCreatedDate.Text = row.Cells[nameof(WeatherEntity.CreatedDate)]?.Value != null
                    ? Convert.ToDateTime(row.Cells[nameof(WeatherEntity.CreatedDate)].Value).ToString("yyy-MM-dd HH:mm")
                    : "";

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
                if (!ValidateRequiredFields())
                    return;

                string code = radDropDownListCode.SelectedItem.Value.ToString();


                var existing = _context.Weathers
                    .FirstOrDefault(x => x.Code == code);

                if (existing != null)
                {
                    RadMessageBox.Show("Record already exists with the same Code!", "Duplicate", MessageBoxButtons.OK, RadMessageIcon.Exclamation);
                    return;
                }

                var weather = new Entity.WeatherEntity
                {
                    Code = radDropDownListCode.SelectedItem.Value.ToString(),
                    Description = radTextBoxDescription.Text,
                    Humidity = decimal.TryParse(radTextBoxHumidity.Text, out var hum) ? hum : 0,
                    Rainfall = decimal.TryParse(radTextBoxRainfall.Text, out var rain) ? rain : 0,
                    WindSpeed = decimal.TryParse(radTextBoxWindSpeed.Text, out var wind) ? wind : 0,
                    Temperature = decimal.TryParse(radTextBoxTemperature.Text, out var temp) ? temp : 0,
                    CreatedBy = Environment.UserName,
                    CreatedDate = DateTime.Now
                };

                _context.Weathers.Add(weather);
                _context.SaveChanges();

                LoadWeatherData();
                RadMessageBox.Show("Weather data saved successfully!", "Success", MessageBoxButtons.OK, RadMessageIcon.Info);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show($"Error saving data: {ex.Message}", "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void weatherUnitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                WeatherUnitsForm unitsForm = new WeatherUnitsForm();
                unitsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void weatherNavigationFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                WeatherNavigationChartForm nav = new WeatherNavigationChartForm();
                nav.Show();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void MarkInvalid(RadTextBox box)
        {
            try
            {
                box.BackColor = Color.MistyRose;
                box.ForeColor = Color.DarkRed;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }

        private void ResetBox(RadTextBox box)
        {
            try
            {
                box.BackColor = Color.White;
                box.ForeColor = Color.Black;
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

                ResetBox(radTextBoxDescription);
                ResetBox(radTextBoxHumidity);
                ResetBox(radTextBoxRainfall);
                ResetBox(radTextBoxWindSpeed);
                ResetBox(radTextBoxTemperature);

                if (radDropDownListCode.SelectedItem == null)
                    isValid = false;

                if (string.IsNullOrWhiteSpace(radTextBoxDescription.Text))
                {
                    MarkInvalid(radTextBoxDescription);
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(radTextBoxHumidity.Text))
                {
                    MarkInvalid(radTextBoxHumidity);
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(radTextBoxRainfall.Text))
                {
                    MarkInvalid(radTextBoxRainfall);
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(radTextBoxWindSpeed.Text))
                {
                    MarkInvalid(radTextBoxWindSpeed);
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(radTextBoxTemperature.Text))
                {
                    MarkInvalid(radTextBoxTemperature);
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

        private void radButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                radDropDownListCode.SelectedIndex = -1;
                radTextBoxDescription.Clear();
                radTextBoxHumidity.Clear();
                radTextBoxRainfall.Clear();
                radTextBoxWindSpeed.Clear();
                radTextBoxTemperature.Clear();
                radTextBoxCreatedBy.Clear();
                radTextBoxCreatedDate.Clear();
                radTextBoxModifiedBy.Clear();
                radTextBoxModifiedDate.Clear();

                radButtonSave.Enabled = true;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);

            }
        }

        private void AllowNumbersOnly(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (char.IsControl(e.KeyChar))
                    return;

                RadTextBox textBox = sender as RadTextBox;


                if (char.IsDigit(e.KeyChar))
                    return;


                if (e.KeyChar == '.' && !textBox.Text.Contains("."))
                    return;


                e.Handled = true;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void AllowAlphaNumericOnly(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (char.IsControl(e.KeyChar))
                    return;

                if (char.IsLetterOrDigit(e.KeyChar))
                    return;

                e.Handled = true;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void AllowAlphabetsOnly(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (char.IsControl(e.KeyChar))
                    return;


                if (char.IsLetter(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
                    return;

                e.Handled = true;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                if (_editingRow != null)
                {
                    CancelEditingRow();
                }


                currentPage = 1;


                LoadWeatherData();

                RadMessageBox.Show(
                    "Data refreshed successfully.",
                    "Refresh",
                    MessageBoxButtons.OK,
                    RadMessageIcon.Info
                );
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }
        private void radGridViewWeather_CellFormatting(object sender, CellFormattingEventArgs e)
        {

            if (e.Row is not GridViewDataRowInfo row)
                return;

            if (e.Column == null || string.IsNullOrEmpty(e.Column.Name))
                return;

            if (row.Cells[nameof(WeatherEntity.WeatherId)]?.Value == null)
                return;


            e.CellElement.ResetValue(LightVisualElement.BackColorProperty);
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty);
            e.CellElement.ResetValue(LightVisualElement.FontProperty);

            int id = Convert.ToInt32(row.Cells[nameof(WeatherEntity.WeatherId)].Value);


            if (_editingRow == row && _editingColumns.Contains(e.Column.Name))
            {
                e.CellElement.DrawFill = true;
                e.CellElement.BackColor = Color.Yellow;
                e.CellElement.ForeColor = Color.Black;
                e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
                return;
            }


            if (_modifiedColumns.TryGetValue(id, out var cols) &&
                cols.Contains(e.Column.Name))
            {
                e.CellElement.DrawFill = true;
                e.CellElement.BackColor = Color.Green;
                e.CellElement.ForeColor = Color.White;
                e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
            }
        }



        private void radGridViewWeather_CellValueChanged(object sender, GridViewCellEventArgs e)
        {
            if (_editingRow == null)
                return;

            if (e.Row is not GridViewDataRowInfo row)
                return;

            if (e.Column == null || string.IsNullOrEmpty(e.Column.Name))
                return;

            if (!_editableColumns.Contains(e.Column.Name))
                return;

            if (row != _editingRow)
                return;


            _editingColumns.Add(e.Column.Name);

            radGridViewWeather.Refresh();
        }



        private void PopulateModifiedColumnsFromDatabase()
        {
            try
            {
                _modifiedColumns.Clear();

                var currentWeathers = _context.Weathers
                    .AsNoTracking()
                    .ToDictionary(w => w.WeatherId, w => w);


                var histories = _context.DeletedModifiedWeathers
                    .AsNoTracking()
                    .GroupBy(h => h.WeatherId)
                    .ToList();

                foreach (var group in histories)
                {
                    if (group == null || !group.Any())
                        continue;

                    int weatherId = group.Key;


                    WeatherEntity current = null;
                    currentWeathers.TryGetValue(weatherId, out current);


                    if (current == null)
                    {
                        var latestHistory = group
                            .OrderByDescending(h => h.ModifiedDate ?? h.DeletedDate ?? h.CreatedDate)
                            .FirstOrDefault();

                        if (latestHistory != null)
                        {
                            current = new WeatherEntity
                            {
                                WeatherId = latestHistory.WeatherId,
                                Humidity = latestHistory.Humidity,
                                Rainfall = latestHistory.Rainfall,
                                WindSpeed = latestHistory.WindSpeed,
                                Temperature = latestHistory.Temperature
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

                        if (h.Humidity != current.Humidity)
                            changedCols.Add(nameof(WeatherEntity.Humidity));

                        if (h.Rainfall != current.Rainfall)
                            changedCols.Add(nameof(WeatherEntity.Rainfall));

                        if (h.WindSpeed != current.WindSpeed)
                            changedCols.Add(nameof(WeatherEntity.WindSpeed));

                        if (h.Temperature != current.Temperature)
                            changedCols.Add(nameof(WeatherEntity.Temperature));
                    }

                    if (changedCols.Count > 0)
                        _modifiedColumns[weatherId] = changedCols;
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(
                    $"Error while loading modified columns:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    RadMessageIcon.Error);
            }


        }

        private void userFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.Show();
        }

        private void userLoginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserLogin loginForm = new UserLogin();
            loginForm.ShowDialog();
        }

    }


}




