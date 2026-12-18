using SanatoriumApp.Data;
using SanatoriumApp.Models;

namespace SanatoriumApp.Pages;

public partial class MyAppointmentsPage : ContentPage
{
    public MyAppointmentsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadAppointments();
    }

    private void LoadAppointments()
    {
        string login = AppData.CurrentUser?.Login ?? string.Empty;
        AppointmentsList.ItemsSource = AppData.Appointments
            .Where(a =>
                a.PatientLogin.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                a.Status == "Подтверждена")
            .OrderBy(a => a.Date)
            .ThenBy(a => a.TimeSlot)
            .ToList();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Appointment appointment)
            return;

        bool confirm = await DisplayAlertAsync(
            "Подтверждение отмены",
            $"Отменить запись на «{appointment.ProcedureTitle}» {appointment.Date:dd.MM.yyyy} в {appointment.TimeSlot}?",
            "Да, отменить",
            "Нет");

        if (!confirm)
            return;

        appointment.Status = "Отменена";
        LoadAppointments();
        await DisplayAlertAsync("Отменено", "Запись отменена, время снова свободно.", "ОК");
    }
}
