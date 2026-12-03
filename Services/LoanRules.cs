namespace LibraryManagementMvc.Services;
public static class LoanRules
{
    public static int DaysLate(DateTime dueDate, DateTime returnDate) => Math.Max(0, (returnDate.Date - dueDate.Date).Days);
    public static decimal FineAmount(DateTime dueDate, DateTime returnDate, decimal dailyRate)
    {
        if (dailyRate < 0) throw new ArgumentOutOfRangeException(nameof(dailyRate));
        return Math.Round(DaysLate(dueDate, returnDate) * dailyRate, 2, MidpointRounding.AwayFromZero);
    }
    public static bool HasCentsOnly(decimal value) => decimal.Round(value, 2) == value;
}
public sealed class LibraryRuleException(string message) : Exception(message);
