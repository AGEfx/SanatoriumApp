using SanatoriumApp.Data;
using SanatoriumApp.Models;

namespace SanatoriumApp.Pages;

public partial class ProceduresPage : ContentPage
{
    public ProceduresPage()
    {
        InitializeComponent();
        ProceduresList.ItemsSource = AppData.Procedures;
    }

    private async void OnBookClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Procedure selectedProcedure)
        {
            await Navigation.PushAsync(new BookingPage(selectedProcedure));
        }
    }

    private async void OnMyAppointmentsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MyAppointmentsPage());
    }
}
