using Microsoft.Maui.Controls;

namespace Journal;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private async void OnChangePinClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChangePinPage());
    }

    private async void OnResetPinClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Reset PIN",
            "This will delete the current PIN. Are you sure?",
            "Yes", "No");

        if (!confirm) return;

        await PinService.ClearPinAsync();

        await DisplayAlert("Reset", "PIN cleared. Please create a new PIN.", "OK");

        await Navigation.PushAsync(new CreatePinPage());
    }
}
