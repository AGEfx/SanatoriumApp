using SanatoriumApp.Data;
using SanatoriumApp.Models;

namespace SanatoriumApp.Pages;

public partial class RegistrationPage : ContentPage
{
    public RegistrationPage()
    {
        InitializeComponent();
    }

    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        string fullName = FullNameEntry.Text?.Trim() ?? string.Empty;
        string login = LoginEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;
        string confirm = ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Ошибка", "Заполните все поля формы.", "ОК");
            return;
        }

        if (password != confirm)
        {
            await DisplayAlert("Ошибка", "Введённые пароли не совпадают.", "ОК");
            return;
        }

        bool exists = AppData.Accounts.Any(a =>
            a.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            await DisplayAlert("Логин занят",
                "Выберите другой логин для учётной записи.", "ОК");
            return;
        }

        AppData.Accounts.Add(new PatientAccount
        {
            FullName = fullName,
            Login = login,
            Password = password
        });

        await DisplayAlert("Готово", "Учётная запись создана. Теперь можно войти.", "ОК");
        await Navigation.PopAsync();
    }
}
