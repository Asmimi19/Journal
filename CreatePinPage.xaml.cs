using Microsoft.Maui.Controls;

namespace Journal
{
    public partial class CreatePinPage : ContentPage
    {
        public CreatePinPage()
        {
            InitializeComponent();
        }

        private async void OnCreatePinClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewPinEntry.Text) || NewPinEntry.Text.Length != 4)
            {
                await DisplayAlert("Error", "PIN must be 4 digits.", "OK");
                return;
            }

            if (NewPinEntry.Text != ConfirmPinEntry.Text)
            {
                await DisplayAlert("Error", "PINs do not match.", "OK");
                return;
            }

            await PinService.SavePinAsync(NewPinEntry.Text);
            await DisplayAlert("Success", "PIN created successfully.", "OK");

            // Navigate to DashboardPage after PIN creation
            await Navigation.PushAsync(new DashboardPage(App.Database));
        }
    }
}
