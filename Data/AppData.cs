using SanatoriumApp.Models;

namespace SanatoriumApp.Data;

public static class AppData
{
    public static PatientAccount? CurrentUser { get; set; }

    public static List<PatientAccount> Accounts { get; } = new()
    {
        new PatientAccount { Login = "ivanov", Password = "123", FullName = "Иванов Алексей" }
    };

    public static List<Procedure> Procedures { get; } = new()
    {
        new Procedure { Id = 1, Title = "Минеральная ванна", Room = "Каб. 104", DurationMin = 20 },
        new Procedure { Id = 2, Title = "Лечебный массаж", Room = "Каб. 208", DurationMin = 30 },
        new Procedure { Id = 3, Title = "Физиотерапия (магнит)", Room = "Каб. 112", DurationMin = 15 }
    };

    public static List<Appointment> Appointments { get; } = new();

    public static bool CanSignIn(string login, string password)
    {
        var user = Accounts.FirstOrDefault(a =>
            a.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
            a.Password == password);

        if (user == null)
            return false;

        CurrentUser = user;
        return true;
    }

    public static (bool IsConflict, string Reason) HasConflict(
        string userLogin, int procedureId, DateTime date, string timeSlot)
    {
        // 1. Все активные записи на выбранную дату
        var activeOnSameDate = Appointments
            .Where(a => a.Status == "Подтверждена" && a.Date.Date == date.Date)
            .ToList();

        // 2. Проверка: не записан ли этот же пациент на ЭТУ ЖЕ процедуру в этот день
        bool alreadyBookedSameProcedure = activeOnSameDate.Any(a =>
            a.PatientLogin.Equals(userLogin, StringComparison.OrdinalIgnoreCase) &&
            a.ProcedureId == procedureId);

        if (alreadyBookedSameProcedure)
            return (true, "Вы уже записаны на эту процедуру на выбранную дату. Чтобы изменить время, сначала отмените текущую запись в разделе «Моё расписание».");

        // 3. Проверка: нет ли у пациента другой процедуры в ТО ЖЕ ВРЕМЯ
        bool patientTimeBusy = activeOnSameDate.Any(a =>
            a.PatientLogin.Equals(userLogin, StringComparison.OrdinalIgnoreCase) &&
            a.TimeSlot.Trim() == timeSlot.Trim());

        if (patientTimeBusy)
            return (true, $"На {timeSlot} у вас уже назначена другая процедура. Выберите другое свободное время.");

        // 4. Проверка: не занят ли кабинет другим отдыхающим на это время
        bool roomBusy = activeOnSameDate.Any(a =>
            a.ProcedureId == procedureId &&
            a.TimeSlot.Trim() == timeSlot.Trim());

        if (roomBusy)
            return (true, $"На {timeSlot} кабинет уже занят другим отдыхающим.");

        return (false, string.Empty);
    }
}
