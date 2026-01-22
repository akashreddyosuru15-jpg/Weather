using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.Charting;
using Telerik.WinControls;
using Telerik.WinControls.UI;

using Weather.Entity;

namespace Weather
{
    public partial class WeatherNavigationChartForm : RadForm
    {
        private readonly AppDbContext _context = new AppDbContext();
        private string SelectedChartType = "Line";
        private readonly string editField = "EditData";
        private readonly string deleteField = "DeleteData";
        private readonly string SaveData = "SaveData";
        private readonly string Value = "Value";
        private readonly string Deleted = "Deleted";
        private readonly string Bar = "Bar";
        private readonly string Line = "Line";

        private GridViewRowInfo _editingRow = null;
        private GridViewColumn _editingColumn = null;

        private HashSet<string> _modifiedCells = new HashSet<string>();


        public WeatherNavigationChartForm()
        {
            try
            {
                InitializeComponent();
                InitializeGrids();
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void InitializeGrids()
        {
            try
            {
                ConfigureGrid(radGridViewRainfall, "Rainfall");
                ConfigureGrid(radGridViewTemperature, "Temperature");
                ConfigureGrid(radGridViewHumidity, "Humidity");
                ConfigureGrid(radGridViewWindSpeed, "WindSpeed");

                radGridViewRainfall.CellClick += Grid_CellClick;
                radGridViewTemperature.CellClick += Grid_CellClick;
                radGridViewHumidity.CellClick += Grid_CellClick;
                radGridViewWindSpeed.CellClick += Grid_CellClick;

                radGridViewRainfall.RowFormatting += Grid_RowFormatting;
                radGridViewTemperature.RowFormatting += Grid_RowFormatting;
                radGridViewHumidity.RowFormatting += Grid_RowFormatting;
                radGridViewWindSpeed.RowFormatting += Grid_RowFormatting;

                radGridViewRainfall.CellFormatting += Grid_CellFormatting;
                radGridViewTemperature.CellFormatting += Grid_CellFormatting;
                radGridViewHumidity.CellFormatting += Grid_CellFormatting;
                radGridViewWindSpeed.CellFormatting += Grid_CellFormatting;

                radGridViewRainfall.CellBeginEdit += Grid_CellBeginEdit;
                radGridViewTemperature.CellBeginEdit += Grid_CellBeginEdit;
                radGridViewHumidity.CellBeginEdit += Grid_CellBeginEdit;
                radGridViewWindSpeed.CellBeginEdit += Grid_CellBeginEdit;

                radCheckBoxRainfall.ToggleStateChanged += (s, e) =>
                    LoadGridData(radGridViewRainfall, "Rainfall", radCheckBoxRainfall.Checked);

                radCheckBoxTemperature.ToggleStateChanged += (s, e) =>
                    LoadGridData(radGridViewTemperature, "Temperature", radCheckBoxTemperature.Checked);

                radCheckBoxHumidity.ToggleStateChanged += (s, e) =>
                    LoadGridData(radGridViewHumidity, "Humidity", radCheckBoxHumidity.Checked);

                radCheckBoxWindSpeed.ToggleStateChanged += (s, e) =>
                    LoadGridData(radGridViewWindSpeed, "WindSpeed", radCheckBoxWindSpeed.Checked);

                radPageViewMain.SelectedPageChanged += radPageViewMain_SelectedPageChanged;

                LoadGridData(radGridViewRainfall, "Rainfall", radCheckBoxRainfall.Checked);
                radGridViewRainfall.BringToFront();
                LoadChart("Rainfall");
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }




        }

        private void ConfigureGrid(RadGridView grid, string type)
        {
            try
            {
                grid.AllowAddNewRow = false;
                grid.AutoGenerateColumns = false;
                grid.ReadOnly = true;

                grid.Columns.Clear();
                grid.Columns.Insert(0, new GridViewTextBoxColumn("SeqNo") { HeaderText = "Seq No", ReadOnly = true, Width = 50 });

                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.WeatherId)) { HeaderText = "Weather ID", ReadOnly = true });
                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.Code)) { HeaderText = "Code", ReadOnly = true });
                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.Description)) { HeaderText = "Description", ReadOnly = true });

                grid.Columns.Add(new GridViewTextBoxColumn(Value) { HeaderText = type, ReadOnly = false });

                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.CreatedBy)) { HeaderText = "Created By", ReadOnly = true });
                grid.Columns.Add(new GridViewDateTimeColumn(nameof(WeatherEntity.CreatedDate)) { HeaderText = "Created Date", ReadOnly = true });
                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.ModifiedBy)) { HeaderText = "Modified By", ReadOnly = true });
                grid.Columns.Add(new GridViewDateTimeColumn(nameof(WeatherEntity.ModifiedDate)) { HeaderText = "Modified Date", ReadOnly = true });

                grid.Columns.Add(new GridViewTextBoxColumn(nameof(WeatherEntity.DeletedBy)) { HeaderText = "Deleted By", ReadOnly = true });
                grid.Columns.Add(new GridViewDateTimeColumn(nameof(WeatherEntity.DeletedDate)) { HeaderText = "Deleted Date", ReadOnly = true });

                var editCol = new GridViewTextBoxColumn(editField) { HeaderText = editField, ReadOnly = true, Width = 60 };
                var deleteCol = new GridViewTextBoxColumn(deleteField) { HeaderText = deleteField, ReadOnly = true, Width = 70 };

                grid.Columns.Add(editCol);
                grid.Columns.Add(deleteCol);

                grid.MasterTemplate.ViewDefinition = new TableViewDefinition();

                grid.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.None;
                foreach (var col in grid.Columns)
                    col.Width = 100;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }


        private void Grid_CellBeginEdit(object sender, GridViewCellCancelEventArgs e)
        {
            try
            {
                if (e.Row is not GridViewDataRowInfo row)
                    return;

                if (e.Column.Name != Value)
                {
                    e.Cancel = true;
                    return;
                }

                _editingRow = row;
                _editingColumn = e.Column;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        //private void Grid_CellValueChanged(object sender, GridViewCellEventArgs e)
        //{
        //    if (_editingRow == null)
        //        return;

        //    if (e.Column.Name != "Value")
        //        return;

        //    int id = Convert.ToInt32(e.Row.Cells["WeatherId"].Value);

        //    if (!_modifiedColumns.ContainsKey(id))
        //        _modifiedColumns[id] = new HashSet<string>();

        //    _modifiedColumns[id].Add("Value");
        //}


        private void LoadGridData(RadGridView grid, string type, bool includeDeleted)
        {
            try
            {
                var list = _context.Weathers
                    .Select(w => new
                    {
                        w.WeatherId,
                        w.Code,
                        w.Description,
                        Value =
                            type == nameof(WeatherEntity.Rainfall) ? w.Rainfall :
                            type == nameof(WeatherEntity.Temperature) ? w.Temperature :
                            type == nameof(WeatherEntity.Humidity) ? w.Humidity :
                            w.WindSpeed,
                        w.CreatedBy,
                        w.CreatedDate,
                        w.ModifiedBy,
                        w.ModifiedDate,
                        w.DeletedBy,
                        w.DeletedDate
                    })
                    .ToList();

                if (!includeDeleted)
                    list = list.Where(x => x.DeletedDate == null).ToList();
                var displayList = list.Select((item, index) => new
                {
                    SeqNo = index + 1,
                    item.WeatherId,
                    item.Code,
                    item.Description,
                    item.Value,
                    item.CreatedBy,
                    item.CreatedDate,
                    item.ModifiedBy,
                    item.ModifiedDate,
                    item.DeletedBy,
                    item.DeletedDate
                }).ToList();

                grid.DataSource = displayList;


                foreach (GridViewRowInfo row in grid.Rows)
                {
                    var deletedCell = row.Cells[nameof(WeatherEntity.DeletedDate)];
                    bool deleted = deletedCell != null && deletedCell.Value != null;

                    var editCell = row.Cells[editField];
                    var deleteCell = row.Cells[deleteField];

                    if (editCell != null) editCell.Value = deleted ? "" : editField;
                    if (deleteCell != null) deleteCell.Value = deleted ? Deleted : deleteField;

                }
                ToggleDeletedColumns(grid, includeDeleted);

            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }
        private void Grid_RowFormatting(object sender, RowFormattingEventArgs e)
        {
            try
            {
                if (!(e.RowElement.RowInfo is GridViewDataRowInfo))
                    return;

                var row = e.RowElement.RowInfo;

                bool isDeleted = row.Cells[nameof(WeatherEntity.DeletedDate)].Value != null &&
                                 row.Cells[nameof(WeatherEntity.DeletedDate)].Value != DBNull.Value;

                if (isDeleted)
                {
                    e.RowElement.DrawFill = true;
                    e.RowElement.BackColor = Color.LightCoral;
                    e.RowElement.ForeColor = Color.White;
                    e.RowElement.NumberOfColors = 1;
                }
                else
                {
                    e.RowElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local);
                    e.RowElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local);
                    e.RowElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local);
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void ToggleDeletedColumns(RadGridView grid, bool show)
        {
            try
            {
                if (grid.Columns.Contains(nameof(WeatherEntity.DeletedBy)))
                    grid.Columns[nameof(WeatherEntity.DeletedBy)].IsVisible = show;

                if (grid.Columns.Contains(nameof(WeatherEntity.DeletedDate)))
                    grid.Columns[nameof(WeatherEntity.DeletedDate)].IsVisible = show;
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void Grid_CellClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                RadGridView grid = sender as RadGridView;
                if (grid == null)
                {
                    var pv = radPageViewMain;
                    if (pv != null)
                    {
                        string t = pv.SelectedPage?.Text ?? "Rainfall";
                        grid = GetGridByField(t);
                    }
                }
                if (grid == null) return;

                GridViewRowInfo row = grid.Rows[e.RowIndex];
                if (row == null) return;

                GridViewColumn col = grid.Columns[e.ColumnIndex];
                if (col == null) return;

                string colName = col.Name;
                int id;
                var idVal = row.Cells[nameof(WeatherEntity.WeatherId)].Value;
                if (idVal == null || !int.TryParse(idVal.ToString(), out id))
                    return;

                bool deleted = row.Cells[nameof(WeatherEntity.DeletedDate)]?.Value != null;
                string type = GetTypeByGrid(grid);


                if (colName == deleteField && !deleted)
                {
                    if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        return;

                    var item = _context.Weathers.FirstOrDefault(w => w.WeatherId == id);
                    if (item == null) return;

                    item.DeletedBy = Environment.UserName;
                    item.DeletedDate = DateTime.Now;

                    _context.SaveChanges();

                    LoadGridData(grid, type, GetCheckbox(grid).Checked);
                    return;
                }


                if (colName == editField && !deleted)
                {
                    var editCell = row.Cells[editField];
                    var valueCell = row.Cells[Value];
                    if (editCell.Value.ToString() == editField)
                    {

                        grid.ReadOnly = false;
                        valueCell.ReadOnly = false;

                        editCell.Value = SaveData;


                        _editingRow = row;
                        _editingColumn = grid.Columns[Value];


                        grid.CurrentRow = row;
                        grid.CurrentColumn = grid.Columns[Value];
                        grid.BeginEdit();
                        return;
                    }

                    string editText = editCell.Value?.ToString() ?? editField;

                    if (grid.Rows.Any(r => r.Cells[editField].Value?.ToString() == SaveData) && row.Cells[editField].Value?.ToString() != SaveData)
                    {
                        MessageBox.Show("Finish editing the current row before editing another.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (editText == editField)
                    {
                        valueCell.ReadOnly = false;
                        editCell.Value = SaveData;
                        grid.BeginEdit();
                        return;
                    }
                    else if (editText == SaveData)
                    {

                        var raw = valueCell.Value?.ToString();
                        if (!decimal.TryParse(raw, out decimal newValue))
                        {
                            MessageBox.Show("Please enter a valid numeric value.", "Invalid value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var item = _context.Weathers.FirstOrDefault(w => w.WeatherId == id);
                        if (item == null) return;

                        switch (type)
                        {
                            case "Rainfall": item.Rainfall = newValue; break;
                            case "Temperature": item.Temperature = newValue; break;
                            case "Humidity": item.Humidity = newValue; break;
                            case "WindSpeed": item.WindSpeed = newValue; break;
                        }

                        item.ModifiedBy = Environment.UserName;
                        item.ModifiedDate = DateTime.Now;
                        valueCell.ReadOnly = true;
                        editCell.Value = editField;


                        grid.EndEdit();
                        grid.ReadOnly = true;
                        _editingRow = null;
                        _editingColumn = null;
                        grid.EndEdit();
                        grid.Refresh();

                        _context.SaveChanges();

                        valueCell.ReadOnly = true;
                        editCell.Value = editField;

                        LoadGridData(grid, type, GetCheckbox(grid).Checked);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private string GetTypeByGrid(RadGridView g)
        {

            if (g == radGridViewRainfall) return "Rainfall";
            if (g == radGridViewTemperature) return "Temperature";
            if (g == radGridViewHumidity) return "Humidity";
            return "WindSpeed";
        }

        private RadGridView GetGridByField(string type)
        {
            if (type == "Rainfall") return radGridViewRainfall;
            if (type == "Temperature") return radGridViewTemperature;
            if (type == "Humidity") return radGridViewHumidity;
            return radGridViewWindSpeed;
        }

        private RadCheckBox GetCheckbox(RadGridView g)
        {
            if (g == radGridViewRainfall) return radCheckBoxRainfall;
            if (g == radGridViewTemperature) return radCheckBoxTemperature;
            if (g == radGridViewHumidity) return radCheckBoxHumidity;
            return
                radCheckBoxWindSpeed;
        }

        private void radPageViewMain_SelectedPageChanged(object sender, EventArgs e)
        {
            try
            {
                var pageView = sender as RadPageView;
                if (pageView == null) return;

                string type = pageView.SelectedPage?.Text ?? "Rainfall";
                RadGridView grid = GetGridByField(type);

                bool includeDeleted =
                    type == "Rainfall" ? radCheckBoxRainfall.Checked :
                    type == "Temperature" ? radCheckBoxTemperature.Checked :
                    type == "Humidity" ? radCheckBoxHumidity.Checked :
                    radCheckBoxWindSpeed.Checked;

                LoadGridData(grid, type, includeDeleted);
                LoadChart(type);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void LoadChart(string type)
        {
            try
            {
                var dataList = _context.Weathers
                    .Where(w => w.DeletedDate == null)
                    .OrderBy(w => w.WeatherId)
                    .Take(63)
                    .ToList();

                var dataWithSeq = dataList
                    .Select((w, idx) => new
                    {
                        SeqNo = idx + 1,
                        Value = type == "Rainfall" ?
                            w.Rainfall :
                            type == "Temperature" ?
                            w.Temperature :
                            type == "Humidity" ?
                            w.Humidity :
                            w.WindSpeed
                    })
                    .ToList();

                int daysPerWeek = 7;
                int totalWeeks = 9;

                var weeklyData = new List<WeeklyDataPoint>();

                if (!(SelectedChartType == Bar))
                {
                    weeklyData.Add(new WeeklyDataPoint("", 0.0));
                }


                for (int weekIndex = 0; weekIndex < totalWeeks; weekIndex++)
                {
                    int startIndex = weekIndex * daysPerWeek;

                    var weekItems = dataWithSeq
                        .Skip(startIndex)
                        .Take(daysPerWeek)
                        .ToList();

                    if (weekItems.Count == 0)
                        break;

                    double avg = weekItems.Average(x => Convert.ToDouble(x.Value));
                    int start = weekItems.First().SeqNo;
                    int end = weekItems.Last().SeqNo;


                    string label = $"Week {weekIndex + 1}\n({start}-{end})";

                    weeklyData.Add(new WeeklyDataPoint(label, avg));
                }

                radChartViewWeather.Series.Clear();
                radChartViewWeather.Axes.Clear();


                radChartViewWeather.ChartElement.Margin = new Padding(5);
                radChartViewWeather.ChartElement.Padding = new Padding(5);
                radChartViewWeather.ChartElement.ShowTitle = true;

                radChartViewWeather.Series.Clear();
                radChartViewWeather.Axes.Clear();

                //var xAxis = new CategoricalAxis
                //{
                //    LabelFitMode = AxisLabelFitMode.MultiLine,
                //    GapLength = 1,
                //    MajorTickInterval = 1,
                //    Title = "Label"
                //};

                //var yAxis = new LinearAxis
                //{
                //    Minimum = 0,
                //    Maximum = CalculateMax(weeklyData),
                //    MajorStep = CalculateStep(weeklyData),
                //    Title = "Avg"
                //};


                Color lineColor = type switch
                {
                    "Rainfall" => Color.RoyalBlue,
                    "Temperature" => Color.Red,
                    "Humidity" => Color.Green,
                    "WindSpeed" => Color.OrangeRed,
                    _ => Color.Blue
                };


                Telerik.WinControls.UI.ChartSeries series;

                if (SelectedChartType == Bar)

                {
                    var barSeries = new BarSeries();
                    barSeries.ShowLabels = false;
                    barSeries.ForeColor = lineColor;
                    barSeries.BackColor = lineColor;
                    barSeries.LegendTitle = $"{type} Weekly Average";

                    foreach (var item in weeklyData)
                    {
                        barSeries.DataPoints.Add(
                            new CategoricalDataPoint(item.Value, item.Label)
                        );
                    }

                    series = barSeries;
                }
                else
                {

                    var lineSeries = new LineSeries();
                    lineSeries.BorderColor = lineColor;
                    lineSeries.LegendTitle = $"{type} Weekly Average";

                    foreach (var item in weeklyData)
                    {
                        lineSeries.DataPoints.Add(
                            new CategoricalDataPoint(item.Value, item.Label)
                        );
                    }

                    series = lineSeries;

                }
                radChartViewWeather.Series.Add(series);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void tabControlChart_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabControlChart.SelectedTab.Text == Line)
                    SelectedChartType = Line;
                else
                    SelectedChartType = Bar;


                string type = radPageViewMain.SelectedPage?.Text ?? "Rainfall";
                LoadChart(type);
            }
            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
        }

        private void Grid_CellFormatting(object sender, CellFormattingEventArgs e)
        {

            try
            {
                if (e.Row is not GridViewDataRowInfo row)
                    return;


                if (e.Column.Name != Value)
                {

                    e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local);
                    e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local);
                    e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local);
                    e.CellElement.ResetValue(LightVisualElement.FontProperty, ValueResetFlags.Local);
                    return;
                }


                if (row.Cells[nameof(WeatherEntity.DeletedDate)].Value != null &&
                    row.Cells[nameof(WeatherEntity.DeletedDate)].Value != DBNull.Value)
                    return;


                if (_editingRow == row && _editingColumn == e.Column)
                {
                    e.CellElement.DrawFill = true;
                    e.CellElement.BackColor = Color.Yellow;
                    e.CellElement.ForeColor = Color.Black;
                    e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
                    return;
                }


                if (row.Cells[nameof(WeatherEntity.ModifiedDate)].Value != null &&
                    row.Cells[nameof(WeatherEntity.ModifiedDate)].Value != DBNull.Value)
                {
                    e.CellElement.DrawFill = true;
                    e.CellElement.BackColor = Color.Green;
                    e.CellElement.ForeColor = Color.White;
                    e.CellElement.Font = new Font(e.CellElement.Font, FontStyle.Bold);
                    return;
                }


                e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local);
                e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local);
                e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local);
                e.CellElement.ResetValue(LightVisualElement.FontProperty, ValueResetFlags.Local);
            }

            catch (Exception ex)
            {
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error);
            }

        }
    }
}












