using System.Globalization;
namespace P8Maui;

public partial class TipPage : ContentPage
{
    public TipPage() { InitializeComponent(); }
    void OnChanged(object? sender, TextChangedEventArgs e) => Calculate();
    void OnPercentChanged(object? sender, ValueChangedEventArgs e) => Calculate();
    void OnNormal(object? sender, EventArgs e) => PercentSlider.Value = 15;
    void OnGenerous(object? sender, EventArgs e) => PercentSlider.Value = 20;
    void Calculate()
    {
        if (BillInput is null || PercentSlider is null || TipOutput is null || TotalOutput is null) return;
        decimal.TryParse(BillInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var bill);
        var tip = bill * (decimal)PercentSlider.Value / 100;
        TipOutput.Text = tip.ToString("F2");
        TotalOutput.Text = (bill + tip).ToString("F2");
    }
}
