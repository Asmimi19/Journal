using Microsoft.Maui.Controls;

namespace Journal
{
    public partial class ChangePinPage : ContentPage
    {
        public ChangePinPage()
        {
            InitializeComponent(); // Links the XAML
        }

        private async void OnChangePinClicked(object sender, EventArgs e)
        {
            // Validate old PIN
            if (!await PinService.VerifyPinAsync(OldPinEntry.Text))
            {
                await DisplayAlert("Error", "Old PIN is incorrect.", "OK");
                return;
            }

            // Check new PIN matches confirm PIN
            if (NewPinEntry.Text != ConfirmPinEntry.Text)
            {
                await DisplayAlert("Error", "New PINs do not match.", "OK");
                return;
            }

            // Save new PIN
            await PinService.ChangePinAsync(NewPinEntry.Text);
            await DisplayAlert("Success", "PIN updated successfully.", "OK");

            // Go back to previous page
            await Navigation.PopAsync();
        }
    }
}
