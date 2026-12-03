namespace LibraryManagementMvc.Services;
public sealed class LibraryClock
{
    private readonly TimeZoneInfo zone;
    public LibraryClock(IConfiguration configuration)
    {
        zone = TimeZoneInfo.FindSystemTimeZoneById(configuration["Library:TimeZoneId"] ?? "Asia/Karachi");
    }
    public DateTime Today => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone).Date;
}
