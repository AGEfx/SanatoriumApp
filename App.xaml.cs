using SanatoriumApp.Pages;

namespace SanatoriumApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navPage = new NavigationPage(new LoginPage())
        {
            BarBackgroundColor = Colors.White,
            BarTextColor = Color.FromArgb("#1A1A1A")
        };
        return new Window(navPage);
    }
}
