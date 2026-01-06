namespace LunaCycle; // Burası x:Class ile aynı olmalı!

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        LoadSavedData();
    }

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        if (int.TryParse(cycleEntry.Text, out int cycleLength))
        {
            DateTime lastDate = lastDatePicker.Date;
            DateTime nextDate = lastDate.AddDays(cycleLength);

            Preferences.Default.Set("last_date", lastDate);
            Preferences.Default.Set("cycle_length", cycleLength);

            UpdateUI(nextDate);
        }
    }

    private void UpdateUI(DateTime nextDate)
    {
        nextDateLabel.Text = nextDate.ToString("dd MMMM yyyy");
        int daysLeft = (nextDate - DateTime.Today).Days;
        daysLeftLabel.Text = daysLeft > 0 ? daysLeft.ToString() : "0";
        resultLayout.IsVisible = true;
    }

    private void LoadSavedData()
    {
        if (Preferences.Default.ContainsKey("last_date"))
        {
            lastDatePicker.Date = Preferences.Default.Get("last_date", DateTime.Today);
            cycleEntry.Text = Preferences.Default.Get("cycle_length", 28).ToString();
            OnCalculateClicked(this, EventArgs.Empty);
        }
    }

    private async void OnGoToDetailsClicked(object sender, EventArgs e)
    {
        
        await Navigation.PushAsync(new DetailsPage());
    }
}