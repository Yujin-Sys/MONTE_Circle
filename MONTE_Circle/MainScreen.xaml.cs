using System;
using Microsoft.Maui.Controls;

namespace MONTE_Circle;

public partial class MainScreen : ContentPage
{
    // guard to avoid infinite event loops while we update UI programmatically
    bool _isUpdating = false;

    public MainScreen()
	{
		InitializeComponent();

        // Default value sa circle ug slider
        radiusSlider.Value = 20;
        UpdateRadius(20);
    }

    // Preset button clicked
    private void PresetButton_Clicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;  
        double value = double.Parse(btn.Text); 
        UpdateRadius(value);
    }

    // Slider changed
    private void RadiusSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (_isUpdating) return;
        double newRadius = e.NewValue;
        UpdateRadius(newRadius);
    }

    // Set button
    private void SetEntry_Clicked(object sender, EventArgs e)
    {
        // Read entry 
        var txt = radiusEntry.Text ?? "";
        if (txt == "" || txt == ".") return;

        // 0-100 values only (changes entry value if not)
        double parsed = double.Parse(txt);
        if (parsed < 0)
        {
            parsed = 0;
        }
        else if (parsed > 100)
        {
            parsed = 100;
        }
        UpdateRadius(parsed);
    }

    // Entry changed (sanitize values)
    private void RadiusEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;
        _isUpdating = true;

        string text = radiusEntry.Text ?? "";

        // allow only digits and one dot
        string sanitized = "";
        bool hasDot = false;
        foreach (char c in text)
        {
            if (char.IsDigit(c))
            {
                sanitized += c;
            }
            else if (c == '.' && !hasDot)
            {
                sanitized += c; hasDot = true;
            }
        }

        // replace text if invalid characters were found
        if (sanitized != text)
        {
            radiusEntry.Text = sanitized;
        }

        _isUpdating = false;
    }

    // Tig update sa mga values
    private void UpdateRadius(double radius)
    {
        _isUpdating = true;

        // show radius
        radiusEntry.Text = radius.ToString("0.##");
        RadiusOverlay.Text = "R: " + radius.ToString("0.##");

        // keep slider same
        radiusSlider.Value = radius;

        // calculate the circle values
        double circumference = 2 * Math.PI * radius;   // 2πr
        double area = Math.PI * radius * radius;       // πr²
        double volume = (4.0 / 3.0) * Math.PI * radius * radius * radius; // 4/3 πr³

        // show results
        circumferenceLabel.Text = circumference.ToString("0.##");
        areaLabel.Text = area.ToString("0.##");
        volumeLabel.Text = volume.ToString("0.##");

        // circle size (radius × 3)
        double visualCircle = radius * 3;
        CircleShape.WidthRequest = visualCircle;
        CircleShape.HeightRequest = visualCircle;

        _isUpdating = false;
    }
}