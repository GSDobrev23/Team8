using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class DashboardService(IStatsRepository stats)
{
    public const int DueSoonDays = 3;

    public DashboardStats GetStats(DateTime today) => stats.GetStats(today.Date, DueSoonDays);
}
