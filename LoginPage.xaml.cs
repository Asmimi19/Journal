using Microsoft.Maui.Controls;

namespace Journal;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // If no PIN exists, navigate to CreatePinPage
        bool hasPin = await PinService.HasPinAsync();
        if (!hasPin)
        {
            await Navigation.PushAsync(new CreatePinPage());
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PinEntry.Text) || PinEntry.Text.Length != 4)
        {
            await DisplayAlert("Error", "Enter a 4-digit PIN", "OK");
            return;
        }

        bool verified = await PinService.VerifyPinAsync(PinEntry.Text);
        if (!verified)
        {
            await DisplayAlert("Error", "Incorrect PIN", "OK");
            return;
        }

        // Navigate to Dashboard
        await Navigation.PushAsync(new DashboardPage(App.Database));
    }
}
