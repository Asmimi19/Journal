namespace Journal;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    // Switch light/dark theme
    private void OnThemeClicked(object sender, EventArgs e)
    {
        if (Application.Current.UserAppTheme == AppTheme.Light)
            Application.Current.UserAppTheme = AppTheme.Dark;
        else
            Application.Current.UserAppTheme = AppTheme.Light;
    }
}