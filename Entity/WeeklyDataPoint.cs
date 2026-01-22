namespace Weather.Entity
{
    public partial class WeeklyDataPoint : Telerik.WinControls.UI.RadForm
    {

        public string Label { get; set; }
        public double Value { get; set; }
        public WeeklyDataPoint(string label, double value)
        {
            Label = label;
            Value = value;
        }
    }
}

