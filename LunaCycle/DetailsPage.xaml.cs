namespace LunaCycle;

public partial class DetailsPage : ContentPage
{
    public DetailsPage()
    {
        InitializeComponent();
    }

    private async void OnSaveDetailsClicked(object sender, EventArgs e)
    {
        
        string mood = moodPicker.SelectedItem?.ToString() ?? "Belirtilmedi";
        string notes = notesEditor.Text;

        await DisplayAlert("Baþarýlý", "Günlük detaylarýnýz kaydedildi.", "Tamam");
        await Navigation.PopAsync(); 
    }
}