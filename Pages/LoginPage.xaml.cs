using SanatoriumApp.Data;

namespace SanatoriumApp.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string login = LoginEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Ошибка ввода",
                "Пожалуйста, заполните оба поля: логин и пароль.", "Понятно");
            return;
        }

        if (!AppData.CanSignIn(login, password))
        {
            await DisplayAlert("Неверные данные",
                "Пользователь с таким логином и паролем не найден.", "Повторить");
            return;
        }

        await Navigation.PushAsync(new ProceduresPage());
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistrationPage());
    }
}
