using SanatoriumApp.Data;
using SanatoriumApp.Models;

namespace SanatoriumApp.Pages;

public partial class BookingPage : ContentPage
{
    private readonly Procedure _procedure;

    public BookingPage(Procedure procedure)
    {
        InitializeComponent();
        _procedure = procedure;
        TitleLabel.Text = procedure.Title;
        InfoLabel.Text = $"{procedure.Room} • {procedure.DurationMin} мин";
        VisitDatePicker.MinimumDate = DateTime.Today;
    }

    private async void OnConfirmBookingClicked(object? sender, EventArgs e)
    {
        if (TimeSlotPicker.SelectedItem is not string selectedSlot)
        {
            await DisplayAlertAsync("Внимание", "Выберите временной слот.", "ОК");
            return;
        }

        DateTime selectedDate = VisitDatePicker.Date ?? DateTime.Today;

        var check = AppData.HasConflict(
            AppData.CurrentUser!.Login,
            _procedure.Id,
            selectedDate,
            selectedSlot);

        if (check.IsConflict)
        {
            await DisplayAlertAsync("Запись невозможна", check.Reason, "Понятно");
            return;
        }

        AppData.Appointments.Add(new Appointment
        {
            Id = AppData.Appointments.Count + 1,
            PatientLogin = AppData.CurrentUser.Login,
            ProcedureId = _procedure.Id,
            ProcedureTitle = _procedure.Title,
            Date = selectedDate,
            TimeSlot = selectedSlot.Trim(),
            Status = "Подтверждена"
        });

        await DisplayAlertAsync("Успешно",
            $"Вы записаны на «{_procedure.Title}» {selectedDate:dd.MM.yyyy} в {selectedSlot}.",
            "ОК");
        await Navigation.PopAsync();
    }
}
